using Npgsql;

namespace ShopService.Data.Context.Helpers
{
    public static class ConnectionsStringHelper
    {
        public static string FromUri(Uri databaseUri)
        {
            string[] userInfo = databaseUri.UserInfo.Split(':');

            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = databaseUri.Host,
                Port = databaseUri.Port,
                Username = userInfo[0],
                Password = userInfo[1],
                Database = databaseUri.LocalPath.TrimStart('/'),
            };

            return builder.ToString();
        }
    }
}
