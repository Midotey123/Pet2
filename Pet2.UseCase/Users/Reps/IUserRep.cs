using Pet2.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Users.Reps
{
    public interface IUserRep
    {
        Task<User> GetById(int id, CancellationToken token = default);
        Task<bool> Add(User user, CancellationToken token = default);
        Task<bool> Update(User user, CancellationToken token = default);
        Task<bool> Delete(User user, CancellationToken token);
        int Save();
        Task<bool> IsUserUnique(string email, string username, CancellationToken token = default);
        Task<bool> IsUsernameUnique(string username, CancellationToken token = default);
        Task<User> GetByUsername(string username, CancellationToken token);
        Task<User> GetByEmail(string email, CancellationToken token);
    }
}
