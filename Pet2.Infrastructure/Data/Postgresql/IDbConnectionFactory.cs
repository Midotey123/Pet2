using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Data.Postgresql
{
    public interface IDbConnectionFactory
    {
        Task<IDbConnection> CreateConnection(CancellationToken token = default);
    }
    public class NpgsqlDbConnectionFactory : IDbConnectionFactory
    {
        private readonly IConfiguration configuration;
        public NpgsqlDbConnectionFactory(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public async Task<IDbConnection> CreateConnection(CancellationToken token = default)
        {
            var connection = new NpgsqlConnection(configuration.GetConnectionString("Postgresql"));
            await connection.OpenAsync();
            return connection;
        }
    }
}
