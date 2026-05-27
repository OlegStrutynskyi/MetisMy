using MetisPlaywright.Utils;
using Microsoft.Playwright;
using Neo4j.Driver;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;
using Config = MetisPlaywright.Utils.Config;

namespace MetisPlaywright.Pages
{
    public class CreateCompanyPage : BasePage
    {
        public CreateCompanyPage(IPage page) : base(page)
        {
        }

        private ILocator FinishLink => Page.Locator("//div[contains(text(),'Finish Setting Up Your Account!')]").First;
        private ILocator FinishSetupBtn => Page.Locator("//a[normalize-space()='Finish Setup']").First;



        public async Task ClickFinishLink() => await FinishLink.ClickAsync();
        public async Task<string?> GetFinishSetupLink()
        {
            var button = FinishSetupBtn;
            string? finishSetupLink = await button.GetAttributeAsync("href");
            return finishSetupLink;
        }



        //API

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


        //PostgreSQL + Neo4j

        public async Task DeleteNewCompanyFromPostgreSQL(string email)
        {
            var query = $"DELETE FROM public.\"Chats\" WHERE \"CompanyId\" = (SELECT \"CompanyId\" FROM public.\"Companies\" WHERE \"SystemAdminEmail\"='{email}'); " +
                $"DELETE FROM public.\"Files\" WHERE \"CompanyId\" = (SELECT \"CompanyId\" FROM public.\"Companies\" WHERE \"SystemAdminEmail\"='{email}'); " +
                $"DELETE FROM schedule.\"AvailabilitySettings\" WHERE \"CompanyId\" = (SELECT \"CompanyId\" FROM public.\"Companies\" WHERE \"SystemAdminEmail\"='{email}'); " +
                $"DELETE FROM schedule.\"UnavailabilitySettings\" WHERE \"CompanyId\" = (SELECT \"CompanyId\" FROM public.\"Companies\" WHERE \"SystemAdminEmail\"='{email}'); " +
                $"DELETE FROM public.\"UserPermissions\" WHERE \"CompanyId\" = (SELECT \"CompanyId\" FROM public.\"Companies\" WHERE \"SystemAdminEmail\"='{email}'); " +
                $"DELETE FROM public.\"Companies\" WHERE \"SystemAdminEmail\"='{email}'; " +
                $"DELETE FROM public.\"Users\" WHERE \"UserName\"='{email}'";
            string connectionString = Config.PostgreSqlConnectionStringTest;
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand command = new NpgsqlCommand(query, connection);
                connection.Open();
                var reader = command.ExecuteReader();
                connection.Close();
            }
        }

        public async Task DeleteNewCompanyFromNeo4j(string email)
        {
            using var driver = GraphDatabase.Driver(Config.Neo4jConnectionStringTest, AuthTokens.Basic(Config.Neo4jUsernameTest, Config.Neo4jPasswordTest));
            await using var session = driver.AsyncSession();

            var cypher1 = $"MATCH (n:Person) WHERE n.Name = '{email}' DETACH DELETE n";

            // start a transaction, run the query, then read results
            await using var tx = await session.BeginTransactionAsync();
            var cursor1 = await tx.RunAsync(cypher1);
            await tx.CommitAsync();
        }
    }
}
