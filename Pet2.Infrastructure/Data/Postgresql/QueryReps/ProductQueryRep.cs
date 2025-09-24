using Dapper;
using Pet2.UseCase.Products.DTOs;
using Pet2.UseCase.Products.QueryReps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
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
        public async Task<List<ProductResponse>> GetAll(int pageNum, int pageSize, CancellationToken token)
        {
            using var connection = await connectionFactory.CreateConnection(token);
            const string sql = """
                select * from "Products"
                limit @PageSize offset @Offset
                """;
            var products = await connection.QueryAsync<ProductResponse>(
                sql,
                new { PageSize = pageSize, Offset = (pageNum - 1) * pageSize });
            return products.ToList();
        }
        public async Task<ProductInfoResponse> GetById(int id, CancellationToken token)
        {
            using var connection = await connectionFactory.CreateConnection(token);
            const string sql = """
                select p.*, c."Id" as "Id", c."Title" as "Title" from "Products" p
                inner join "Companies" c on p."CompanyId" = c."Id"
                where p."Id" = @Id
                """;
            var products = await connection.QueryAsync<ProductInfoResponse, CompanyResponse, ProductInfoResponse>(
                sql,
                (product, company) =>
                {
                    product.Company = company;
                    return product;
                },
                new { Id = id },
                splitOn: "Id");
            return products.Count() > 0 ? products.First() : null;
        }
        public async Task<List<ProductResponse>> GetByFilters(
            int pageNum, int pageSize, int? size, int? minPrice, int? maxPrice, int? companyId, CancellationToken token)
        {
            using var connection = await connectionFactory.CreateConnection(token);
            string sql = """
                select * from "Products"
                where "Id" > 0
                """;
            if (size != null)
                sql += "\n and \"Size\" = @Size";
            if (minPrice != null)
                sql += "\nand \"Price\" > @MinPrice";
            if (maxPrice != null)
                sql += "\nand \"Price\" < @MaxPrice";
            if (companyId != null)
                sql += "\nand \"CompanyId\" =  @CompanyId";
            sql += "\nlimit @PageSize offset @Offset";
            var products = await connection.QueryAsync<ProductResponse>(
                sql,
                new
                {
                    PageSize = pageSize,
                    Offset = (pageNum - 1) * pageSize,
                    Size = size,
                    MinPrice = minPrice,
                    MaxPrice = maxPrice,
                    CompanyId = companyId
                });
            return products.ToList();
        }
        public async Task<List<ProductResponse>> GetByName(string name, CancellationToken token = default)
        {
            using var connection = await connectionFactory.CreateConnection();
            const string sql = """
                select * from "Products"
                where Lower("Name") like Lower(@Name);
                """;
            name = $"%{name}%";
            var products = await connection.QueryAsync<ProductResponse>(sql, new { Name = name });
            return products.ToList();
        }
    }
}
