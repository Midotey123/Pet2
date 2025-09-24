using Pet2.UseCase.Orders.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Orders.QueryReps
{
    public interface IOrderQueryRep
    {
        Task<List<OrderResponse>> GetAllByUserId(int userId, CancellationToken token);
        Task<OrderInfoResponse> GetById(int id, CancellationToken token);
    }
}
