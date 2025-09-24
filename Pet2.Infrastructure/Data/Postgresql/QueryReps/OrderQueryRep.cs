using Dapper;
using Pet2.Domain.Enums;
using Pet2.Domain.Models;
using Pet2.UseCase.Orders.DTOs;
using Pet2.UseCase.Orders.QueryReps;
using Pet2.UseCase.Products.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Data.Postgresql.QueryReps
{
    public class OrderQueryRep : IOrderQueryRep
    {
        private readonly IDbConnectionFactory connectionFactory;
        public OrderQueryRep(IDbConnectionFactory connectionFactory)
        {
            this.connectionFactory = connectionFactory;
        }
        public async Task<List<OrderResponse>> GetAllByUserId(int userId, CancellationToken token)
        {
            using var connection = await connectionFactory.CreateConnection();
            const string sql = """
                select * from "Orders"
                where "UserId" = @UserId
                """;
            var orders = await connection.QueryAsync<OrderResponse>(sql, new { UserId = userId });
            orders.ToList().ForEach(o => o.Status = ((OrderStatus)int.Parse(o.Status)).ToString());
            return orders.ToList();
        }
        public async Task<OrderInfoResponse> GetById(int id, CancellationToken token)
        {
            using var connection = await connectionFactory.CreateConnection();
            const string sql = """
                select o.*, p.* from "Orders" o
                join "OrderProduct" oP on oP."OrderId" = o."Id"
                join "Products" p on p."Id" = oP."ProductId"
                where o."Id" = @Id;
                """;
            var ordersDict = new Dictionary<int, OrderInfoResponse>();
            var orders = await connection
                .QueryAsync<OrderInfoResponse, ProductResponse, OrderInfoResponse>(
                sql,
                (order, product) =>
                {
                    if (ordersDict.TryGetValue(order.Id, out OrderInfoResponse existingOrder))
                        order = existingOrder;
                    else
                    {
                        order.Status = ((OrderStatus)int.Parse(order.Status)).ToString();
                        ordersDict.Add(order.Id, order);
                    }
                    order.Products.Add(product);
                    return order;
                },
                new { Id = id },
                splitOn: "Id");
            return ordersDict.Count > 0 ? ordersDict[id] : null;
        }
    }
}
