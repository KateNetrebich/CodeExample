using ShopService.Data.Context.Helpers;

namespace ShopService.Data.Context.Options
{
    public class ConnectionOptions : IConnectionOptions
    {
        private const string ConnectionStringEnvironmentName = "DATABASE_URL";
        public string? ConnectionString => ConnectionStringEnvironment ?? ConnectionStringConfig;

        public string? ConnectionStringConfig { get; set; }

        public string? ConnectionStringEnvironment
        {
            get
            {
                string? connectionString = Environment.GetEnvironmentVariable(ConnectionStringEnvironmentName);
                Uri? uri;
                bool isUri = Uri.TryCreate(connectionString, UriKind.Absolute, out uri);
                if (isUri && uri is not null)
                {
                    return ConnectionsStringHelper.FromUri(uri);
                }

                return connectionString;
            }
        }
    }
}
