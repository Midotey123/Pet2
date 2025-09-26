using Pet2.Domain.Models;
using Pet2.UseCase.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Data.Postgresql.Reps
{
    public class UserRoleRep : IUserRoleRep
    {
        private AppWriteDbContext context;
        public UserRoleRep(AppWriteDbContext context)
        {
            this.context = context;
        }
        public async Task<bool> Add(UserRole userRole, CancellationToken token = default)
        {
            if (userRole == null)
                return false;
            await context.UserRole.AddAsync(userRole, token);
            return true;
        }
    }
}
