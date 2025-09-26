using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Auth;
using Pet2.UseCase.Orders.DTOs;
using Pet2.UseCase.Orders.QueryReps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Orders.Queries
{
    public class GetAllOrdersByUserQuery : IQuery<List<OrderResponse>>
    {
        //public int UserId { get; set; }
        //public GetAllOrdersByUserQuery(int userId)
        //{
        //    UserId = userId;
        //}
    }
    public class GetAllOrdersByUserQueryHandler(
        IOrderQueryRep rep,
        IUserContext userContext)
        : IQueryHandler<GetAllOrdersByUserQuery, List<OrderResponse>>
    {
        public async Task<Result<List<OrderResponse>>> Handle(GetAllOrdersByUserQuery query, CancellationToken token = default)
        {
            return Result<List<OrderResponse>>.Success(await rep.GetAllByUserId(userContext.UserId, token));
        }
    }
}
