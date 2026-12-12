using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace SER.Utilitties.NetCore.Configuration
{
    public class SERRestOptions
    {
        public bool EnableAudit { get; set; }
        /// <summary>
        /// Gets or sets the concrete type of the <see cref="DbContextType"/> used by the
        /// Graphql auto reflection stores. If this property is not populated,
        /// an exception is thrown at runtime when trying to use the stores.
        /// </summary>
        public Type DbContextType { get; set; }
        public string ConnectionString { get; set; }

        /// <summary>
        /// When set, the raw queries open their connections here instead of from ConnectionString,
        /// e.g. from an NpgsqlDataSource that supplies RDS IAM tokens.
        /// </summary>
        public Func<NpgsqlConnection> ConnectionFactory { get; set; }

        /// <summary>
        /// An explicit connection string wins; otherwise ConnectionFactory, then ConnectionString.
        /// </summary>
        public NpgsqlConnection CreateConnection(string connectionString = null) =>
            connectionString is null && ConnectionFactory is not null
                ? ConnectionFactory()
                : new NpgsqlConnection(connectionString ?? ConnectionString);

        public bool EnableCustomFilter { get; set; }
        public bool DebugMode { get; set; }
        public string NameCustomFilter { get; set; }
    }
}
