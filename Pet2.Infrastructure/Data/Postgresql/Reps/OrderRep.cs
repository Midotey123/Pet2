using Microsoft.EntityFrameworkCore;
using Pet2.Domain.Models;
using Pet2.UseCase.Orders.Reps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Data.Postgresql.Reps
{
    public class OrderRep : IOrderRep
    {
        private readonly AppWriteDbContext context;
        public OrderRep(AppWriteDbContext context)
        {
            this.context = context;
        }
        public async Task<Order> GetById(int id, CancellationToken token = default)
        {
            return await context.Orders
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync(token);
        }
        public async Task<int> Add(Order order, CancellationToken token = default)
        {
            if (order == null)
                return 0;
            await context.Orders.AddAsync(order, token);
            var id = context.Orders.Entry(order).Property(e => e.Id).CurrentValue;
            return id;
        }
        public async Task<bool> Delete(Order order, CancellationToken token)
        {
            if (order == null)
                return false;
            if (!await context.Orders
                .Where(u => u.Id == order.Id)
                .AnyAsync(token))
                return false;
            context.Orders.Remove(order);
            return true;
        }
        public int Save()
        {
            return context.SaveChanges();
        }
    }
}
