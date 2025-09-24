using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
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
        //public int UserId { get; set; }
        public GetOrderInfoByUserQuery(int id/*, int userId*/)
        {
            Id = id;
            //UserId = userId;
        }
    }
    public class GetOrderInfoByUserQueryHandler(IOrderQueryRep rep)
        : IQueryHandler<GetOrderInfoByUserQuery, OrderInfoResponse>
    {
        public async Task<Result<OrderInfoResponse>> Handle(GetOrderInfoByUserQuery query, CancellationToken token = default)
        {
            return Result<OrderInfoResponse>.Success(await rep.GetById(query.Id, token));
        }
    }
}
