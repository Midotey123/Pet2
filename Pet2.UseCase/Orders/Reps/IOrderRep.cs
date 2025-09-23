using Pet2.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Orders.Reps
{
    public interface IOrderRep
    {
        Task<Order> GetById(int id, CancellationToken token = default);
        Task<int> Add(Order order, CancellationToken token = default);
        Task<bool> Delete(Order order, CancellationToken token);
        int Save();
    }
}
