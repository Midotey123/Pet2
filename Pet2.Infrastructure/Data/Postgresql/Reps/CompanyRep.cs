using Microsoft.EntityFrameworkCore;
using Pet2.Domain.Models;
using Pet2.UseCase.Companies.Reps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Data.Postgresql.Reps
{
    public class CompanyRep : ICompanyRep
    {
        private readonly AppWriteDbContext context;
        public CompanyRep(AppWriteDbContext context)
        {
            this.context = context;
        }
        public async Task<Company> GetById(int id, CancellationToken token = default)
        {
            return await context.Companies
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync(token);
        }
        public async Task<bool> Add(Company company, CancellationToken token = default)
        {
            if (company == null)
                return false;
            await context.Companies.AddAsync(company, token);
            return true;
        }
        public async Task<bool> Delete(Company company, CancellationToken token)
        {
            if (company == null)
                return false;
            if (!await context.Companies
                .Where(u => u.Id == company.Id)
                .AnyAsync(token))
                return false;
            context.Companies.Remove(company);
            return true;
        }
        public int Save()
        {
            return context.SaveChanges();
        }
        public async Task<bool> IsTitleUnique(string title, CancellationToken token = default)
        {
            return !await context.Companies
                .Where(c => c.Title.ToLower() == title.ToLower())
                .AnyAsync(token);
        }

    }
}
