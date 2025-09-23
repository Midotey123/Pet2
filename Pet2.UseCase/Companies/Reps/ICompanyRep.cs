using Pet2.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Companies.Reps
{
    public interface ICompanyRep
    {
        Task<Company> GetById(int id, CancellationToken token = default);
        Task<bool> Add(Company company, CancellationToken token = default);
        Task<bool> Delete(Company company, CancellationToken token);
        int Save();
        Task<bool> IsTitleUnique(string title, CancellationToken token = default);
    }
}
