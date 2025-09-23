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
        Task<List<ProductResponse>> GetAll(CancellationToken token);
        Task<ProductInfoResponse> GetById(int id, CancellationToken token);
    }
}
