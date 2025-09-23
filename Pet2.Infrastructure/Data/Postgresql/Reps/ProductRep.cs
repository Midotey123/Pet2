using Microsoft.EntityFrameworkCore;
using Pet2.Domain.Models;
using Pet2.UseCase.Products.Reps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Pet2.Infrastructure.Data.Postgresql.Reps
{
    public class ProductRep : IProductRep
    {
        private AppWriteDbContext context;
        public ProductRep(AppWriteDbContext context)
        {
            this.context = context;
        }
        public async Task<Product> GetById(int id, CancellationToken token = default)
        {
            return await context.Products
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync(token);
        }
        public async Task<bool> Add(Product product, CancellationToken token = default)
        {
            if (product == null)
                return false;
            await context.Products.AddAsync(product, token);
            return true;
        }
        public async Task<bool> Update(Product product, CancellationToken token = default)
        {
            if (product == null)
                return false;
            if (!await context.Products
                .Where(u => u.Id == product.Id)
                .AnyAsync(token))
                return false;
            context.Products.Update(product);
            return true;
        }
        public async Task<bool> Delete(Product product, CancellationToken token)
        {
            if (product == null)
                return false;
            if (!await context.Products
                .Where(u => u.Id == product.Id)
                .AnyAsync(token))
                return false;
            context.Products.Remove(product);
            return true;
        }
        public int Save()
        {
            return context.SaveChanges();
        }
        public async Task<bool> IsProductUnique(string name, int companyId, CancellationToken token = default)
        {
            return !await context.Products
                .Where(c => c.Name.ToLower() == name.ToLower() && c.CompanyId == companyId)
                .AnyAsync(token);
        }
    }
}
