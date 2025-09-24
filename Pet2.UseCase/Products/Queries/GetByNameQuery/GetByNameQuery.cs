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

namespace Pet2.UseCase.Products.Queries.GetByNameQuery
{
    public class GetByNameQuery : IQuery<List<ProductResponse>>
    {
        public string Name { get; set; }
        public GetByNameQuery(string name)
        {
            Name = name;
        }
    }
    public class GetByNameQueryHandler(IProductQueryRep rep)
        : IQueryHandler<GetByNameQuery, List<ProductResponse>>
    {
        public async Task<Result<List<ProductResponse>>> Handle(GetByNameQuery query, CancellationToken token = default)
        {
            return Result<List<ProductResponse>>.Success(await rep.GetByName(query.Name, token));
        }
    }
}
