using Dapper;
using Pet2.UseCase.Products.DTOs;
using Pet2.UseCase.Products.QueryReps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Data.Postgresql.QueryReps
{
    public class ProductQueryRep : IProductQueryRep
    {
        private readonly IDbConnectionFactory connectionFactory;
        public ProductQueryRep(IDbConnectionFactory connectionFactory)
        {
            this.connectionFactory = connectionFactory;
        }
        public async Task<List<ProductResponse>> GetAll(CancellationToken token)
        {
            using var connection = await connectionFactory.CreateConnection(token);
            const string sql = """
                select * from "Products";
                """;
            var products = await connection.QueryAsync<ProductResponse>(sql);
            return products.ToList();
        }
    }
}
