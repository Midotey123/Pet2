using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Products.DTOs;
using Pet2.UseCase.Products.QueryReps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Products.Queries.GetAllProductsQuery
{
    public class GetAllProductsQuery : IQuery<List<ProductResponse>>
    {
        public int PageNum { get; set; }
        public int PageSize { get; set; }
        public GetAllProductsQuery(int pageNum, int pageSize)
        {
            PageNum = pageNum;
            PageSize = pageSize;
        }
    }
    public class GetAllProductsQueryHandler(IProductQueryRep rep)
        : IQueryHandler<GetAllProductsQuery, List<ProductResponse>>
    {
        public async Task<Result<List<ProductResponse>>> Handle(GetAllProductsQuery query, CancellationToken token = default)
        {
            return Result<List<ProductResponse>>.Success(await rep.GetAll(query.PageNum, query.PageSize, token));
        }
    }
}
