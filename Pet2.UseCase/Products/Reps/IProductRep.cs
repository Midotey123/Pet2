using Pet2.Domain.Models;
using Pet2.UseCase.Products.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Products.Reps
{
    public interface IProductRep
    {
        Task<Product> GetById(int id, CancellationToken token = default);
        Task<bool> Add(Product product, CancellationToken token = default);
        Task<bool> Update(Product product, CancellationToken token);
        Task<bool> Delete(Product product, CancellationToken token);
        int Save();
        Task<bool> IsProductUnique(string name, int companyId, CancellationToken token = default);

    }
}
