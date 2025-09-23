using Pet2.Domain.Models;
using Pet2.UseCase.Orders.Reps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Data.Postgresql.Reps
{
    public class OrderProductRep : IOrderProductRep
    {
        private readonly AppWriteDbContext context;
        public OrderProductRep(AppWriteDbContext context)
        {
            this.context = context;
        }
        public async Task<bool> Add(OrderProduct orderProduct, CancellationToken token = default)
        {
            if (orderProduct == null)
                return false;
            await context.OrderProduct.AddAsync(orderProduct, token);
            return true;
        }
    }
}
