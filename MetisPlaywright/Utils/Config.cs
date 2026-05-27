namespace MetisPlaywright.Utils
{
    public static class Config
    {
        public static string BaseUrl => "https://app-web-metis-test-uksouth-3ijrwlqbxpdr6.azurewebsites.net/";
        public static string BaseUrlAPI => "https://app-api-metis-test-uksouth-3ijrwlqbxpdr6.azurewebsites.net/api/";
        public static string InvalidEmail => "aaa.com";
        public static string IncorrectEmail => "aaa@example.com";
        public static string IncorrectPassword => "aaa123!";
        public static string CorrectEmail => "oleg.strutynskyi@digitalplanning.tech";
        public static string CorrectPassword => "Test123!";
        

        //new user for autotests
        public static string NewAutotestsUser => "metis_autotests_new@endtest-mail.io";

        //existing users for autotests
        //default user for autotests
        public static string CorrectEmailAutoTests1 => "metis_autotests1@endtest-mail.io"; // "oleg.strutynskyi+autotests1@digitalplanning.tech"
        public static string CorrectPasswordAutoTests1 => "Test123!";
        public static string AutoTests1FirstName => "AutoTestUserOne";
        public static string AutoTests1LastName => "AutoTestLastName";
        public static string AutoTests1Company => "AutoTestCompanyOne";
        public static string DefaultCoreLabel => "Job";

        //user with no custom data for autotests
        public static string CorrectEmailEmptyAutoTests1 => "metis_autotests_empty@endtest-mail.io"; 
        public static string AutoTestsEmptyFirstName => "AutoTestUserEmpty";
        public static string AutoTestsEmptyLastName => "AutoTestLastName";
        public static string AutoTestsEmptyCompany => "AutoTestCompanyEmpty";

        //existing customer for autotests
        public static string AutoTestsCustomer1 => "DONT DELETE Customer 1";

        //existing contexs for autotests
        public static string AutoTestsContext1 => "DONT DELETE Context 1";


        //New company
        public static string CorrectEmailNewCompany1 => "metis_autotests_new@endtest-mail.io";
        

        //DB
        public static string Neo4jConnectionStringTest => "neo4j+s://4f1d2c8b.databases.neo4j.io";
        public static string Neo4jUsernameTest => "neo4j";
        public static string Neo4jPasswordTest => "0hfQ_UxUfOvesJ4Z7RNxFGjSFA2pdd1Nov1iVC6zAwY";
        public static string PostgreSqlConnectionStringTest => "Server=psql-metis-test-uksouth-3ijrwlqbxpdr6.postgres.database.azure.com;Database=postgres;Port=5432;User Id=metispostgresadmin;Password=nQTp60vGzRzkNUsCQJXGrNn5ufiWI652;Ssl Mode=Prefer;";
    }
}
