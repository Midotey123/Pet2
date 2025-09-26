using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Auth;
using Pet2.UseCase.Orders.DTOs;
using Pet2.UseCase.Orders.QueryReps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Orders.Queries
{
    public class GetOrderInfoByUserQuery : IQuery<OrderInfoResponse>
    {
        public int Id { get; set; }
        public GetOrderInfoByUserQuery(int id)
        {
            Id = id;
        }
    }
    public class GetOrderInfoByUserQueryHandler(
        IOrderQueryRep rep,
        IUserContext userContext)
        : IQueryHandler<GetOrderInfoByUserQuery, OrderInfoResponse>
    {
        public async Task<Result<OrderInfoResponse>> Handle(GetOrderInfoByUserQuery query, CancellationToken token = default)
        {
            var order = await rep.GetById(query.Id, token);
            if (order == null)
                return Result<OrderInfoResponse>.Success(order);
            if (userContext.UserId != order.UserId)
                return Result<OrderInfoResponse>.Failure("Not current user's order!");
            return Result<OrderInfoResponse>.Success(order);
        }
    }
}
