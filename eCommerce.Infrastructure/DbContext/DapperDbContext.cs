using AutoMapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Npgsql;

namespace eCommerce.Infrastructure.DbContext
{
    public class DapperDbContext
    {
        private readonly IConfiguration _configuration;
        private readonly IDbConnection _connection;
        public DapperDbContext(IConfiguration configuration)
        {
            _configuration = configuration;
            string? connectionStringTemplate = _configuration.GetConnectionString("PostgresConnection")!;
            string connectionString = connectionStringTemplate
       .Replace("$POSTGRES_HOST", Environment.GetEnvironmentVariable("POSTGRES_HOST"))
       .Replace("$POSTGRES_PASSWORD", Environment.GetEnvironmentVariable("POSTGRES_PASSWORD"))
       .Replace("$POSTGRES_DATABASE", Environment.GetEnvironmentVariable("POSTGRES_DATABASE"))
       .Replace("$POSTGRES_PORT", Environment.GetEnvironmentVariable("POSTGRES_PORT"))
       .Replace("$POSTGRES_USER", Environment.GetEnvironmentVariable("POSTGRES_USER"));



            _connection = new NpgsqlConnection(connectionString);

            // Initialize your database connection here
        }

        public IDbConnection DbConnection => _connection;
    }
}
