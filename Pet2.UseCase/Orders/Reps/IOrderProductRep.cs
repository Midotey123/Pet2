using Pet2.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Orders.Reps
{
    public interface IOrderProductRep
    {
        Task<bool> Add(OrderProduct orderProduct, CancellationToken token = default);
    }
}
