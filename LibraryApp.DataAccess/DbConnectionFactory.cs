using System.Configuration;

namespace LibraryApp.DataAccess
{
    public static class DbConnectionFactory
    {
        public static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["LibraryDb"].ConnectionString;
    }
}