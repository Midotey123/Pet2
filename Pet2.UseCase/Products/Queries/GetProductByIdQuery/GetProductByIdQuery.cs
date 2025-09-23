using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Products.DTOs;
using Pet2.UseCase.Products.QueryReps;
using Pet2.UseCase.Products.Reps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Products.Queries.GetProductByIdQuery
{
    public class GetProductByIdQuery : IQuery<ProductInfoResponse>
    {
        public int Id { get; set; }
        public GetProductByIdQuery(int id)
        {
            Id = id;
        }
    }
    public class GetProductByIdQueryHandler(IProductQueryRep rep)
        : IQueryHandler<GetProductByIdQuery, ProductInfoResponse>
    {
        public async Task<Result<ProductInfoResponse>> Handle(GetProductByIdQuery query, CancellationToken token = default)
        {
            return Result<ProductInfoResponse>.Success(await rep.GetById(query.Id, token));
        }
    }
}
