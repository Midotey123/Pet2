using Pet2.UseCase.Products.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Products.QueryReps
{
    public interface IProductQueryRep
    {
        Task<List<ProductResponse>> GetAll(int pageNum, int pageSize, CancellationToken token);
        Task<List<ProductResponse>> GetByFilters(
            int pageNum, int pageSize, int? size, int? minPrice, int? maxPrice, int? companyId, CancellationToken token);
        Task<ProductInfoResponse> GetById(int id, CancellationToken token);
        Task<List<ProductResponse>> GetByName(string name, CancellationToken token = default);
    }
}
