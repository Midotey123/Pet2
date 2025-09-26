using Microsoft.EntityFrameworkCore;
using Pet2.Domain.Models;
using Pet2.UseCase.Users.Reps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Data.Postgresql.Reps
{
    public class UserRep : IUserRep
    {
        private readonly AppWriteDbContext context;
        public UserRep(AppWriteDbContext context)
        {
            this.context = context;
        }
        public Task<User> GetById(int id, CancellationToken token = default)
        {
            return context.Users
                .Where(u => u.Id == id)
                .FirstOrDefaultAsync(token);
        }
        public async Task<int> Add(User user, CancellationToken token = default)
        {
            if (user == null)
                return 0;
            await context.Users.AddAsync(user, token);
            return context.Users.Entry(user).Property(u => u.Id).CurrentValue;
        }
        public async Task<bool> Update(User user, CancellationToken token = default)
        {
            if (user == null)
                return false;
            if(!await context.Users
                .Where(u => u.Id == user.Id)
                .AnyAsync(token))
                return false;
            context.Users.Update(user);
            return true;
        }
        public async Task<bool> Delete(User user, CancellationToken token)
        {
            if (user == null)
                return false;
            if (!await context.Users
                .Where(u => u.Id == user.Id)
                .AnyAsync(token))
                return false;
            context.Users.Remove(user);
            return true;
        }
        public int Save()
        {
            return context.SaveChanges();
        }
        public async Task<bool> IsUserUnique(string email, string username, CancellationToken token = default)
        {
            return !await context.Users
                .Where(u => u.Email.ToLower() == email.ToLower() || u.Username.ToLower() == username.ToLower())
                .AnyAsync(token);
        }
        public async Task<bool> IsUsernameUnique(string username, CancellationToken token = default)
        {
            return !await context.Users
                .Where(u => u.Username.ToLower() == username.ToLower())
                .AnyAsync(token);
        }

        public async Task<User> GetByUsername(string username, CancellationToken token)
        {
            return await context.Users
                .Where(u => u.Username.ToLower() == username.ToLower())
                .FirstOrDefaultAsync(token);
        }
        public async Task<User> GetByEmail(string email, CancellationToken token)
        {
            return await context.Users
                .Where(u => u.Email.ToLower() == email.ToLower())
                .FirstOrDefaultAsync(token);
        }
    }
}
