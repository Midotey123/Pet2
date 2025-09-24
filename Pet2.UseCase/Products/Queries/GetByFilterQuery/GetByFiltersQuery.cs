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

namespace Pet2.UseCase.Products.Queries.GetByFilterQuery
{
    public class GetByFiltersQuery : IQuery<List<ProductResponse>>
    {
        public int PageNum { get; set; }
        public int PageSize { get; set; }
        public int? Size { get; set; }
        public int? MinPrice { get; set; }
        public int? MaxPrice { get; set; }
        public int? CompanyId { get; set; }
        public GetByFiltersQuery(
            int pageNum, int pageSize,
            int? size, int? minPrice, int? maxPrice, int? companyId)
        {
            PageNum = pageNum;
            PageSize = pageSize;
            Size = size;
            MinPrice = minPrice;
            MaxPrice = maxPrice;
            CompanyId = companyId;
        }
    }
    public class GetByFiltersQueryHandler(IProductQueryRep rep)
        : IQueryHandler<GetByFiltersQuery, List<ProductResponse>>
    {
        public async Task<Result<List<ProductResponse>>> Handle(GetByFiltersQuery query, CancellationToken token = default)
        {
            if (query.Size is null && query.MinPrice is null && query.MaxPrice is null && query.CompanyId is null)
                return Result<List<ProductResponse>>.Failure("All filter is null. Nothing to filter!");
            if (query.MinPrice != null && query.MaxPrice != null)
                if (query.MinPrice > query.MaxPrice)
                    return Result<List<ProductResponse>>.Failure("Min price can't be more than max price!");
            return Result<List<ProductResponse>>.Success(await rep.GetByFilters(
                query.PageNum, query.PageSize, query.Size, query.MinPrice, query.MaxPrice, query.CompanyId, token));
        }
    }

}
