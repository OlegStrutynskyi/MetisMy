using Azure.Core;
using Azure.Identity;
using MetisPlaywright.Utils;
using Microsoft.Playwright;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace MetisPlaywright.API
{
    public class ApiMethods
    {
        public async Task<IAPIRequestContext> CreateRequestContext()
        {
            var playwright = await Playwright.CreateAsync();
            var requestContext = await playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = Config.BaseUrlAPI,
                IgnoreHTTPSErrors = true,
                //ExtraHTTPHeaders = new Dictionary<string, string>
                //{
                //    { "Authorization", "Bearer your_api_token" },
                //    { "Content-Type", "application/json" }
                //}
            });
            return requestContext;
        }
        
        public async Task<string> GetToken()
        {
            var requestContext = await CreateRequestContext();
            var response = await requestContext.PostAsync("auth/login?no-cache=true", new APIRequestContextOptions
            {
                DataObject = new
                {
                    email = Config.CorrectEmailAutoTests1,
                    password = Config.CorrectPasswordAutoTests1,
                    rememberMe = true
                }
            });
            var jsonResponse = await response.JsonAsync();
            var token = jsonResponse.Value.GetProperty("accessToken").ToString();
            return token;
        }


        //PostgreSQL
        
        public async Task DeleteNewCompanyFromDB(string email)
        {
            var query = $"DELETE FROM public.\"Chats\" WHERE \"CompanyId\" = (SELECT \"CompanyId\" FROM public.\"Companies\" WHERE \"SystemAdminEmail\"='{email}'); " +
                $"DELETE FROM public.\"Files\" WHERE \"CompanyId\" = (SELECT \"CompanyId\" FROM public.\"Companies\" WHERE \"SystemAdminEmail\"='{email}'); " +
                $"DELETE FROM schedule.\"AvailabilitySettings\" WHERE \"CompanyId\" = (SELECT \"CompanyId\" FROM public.\"Companies\" WHERE \"SystemAdminEmail\"='{email}'); " +
                $"DELETE FROM schedule.\"UnavailabilitySettings\" WHERE \"CompanyId\" = (SELECT \"CompanyId\" FROM public.\"Companies\" WHERE \"SystemAdminEmail\"='{email}'); " +
                $"DELETE FROM public.\"UserPermissions\" WHERE \"CompanyId\" = (SELECT \"CompanyId\" FROM public.\"Companies\" WHERE \"SystemAdminEmail\"='{email}'); " +
                $"DELETE FROM public.\"Companies\" WHERE \"SystemAdminEmail\"='{email}'; " +
                $"DELETE FROM public.\"Users\" WHERE \"UserName\"='{email}'";
            string connectionString = @$"Server=psql-metis-test-uksouth-3ijrwlqbxpdr6.postgres.database.azure.com;Database=postgres;Port=5432;User Id=metispostgresadmin;Password=nQTp60vGzRzkNUsCQJXGrNn5ufiWI652;Ssl Mode=Prefer;";
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand command = new NpgsqlCommand(query, connection);
                connection.Open();
                var reader = command.ExecuteReader();
                connection.Close();
            }
        }
    }
}
