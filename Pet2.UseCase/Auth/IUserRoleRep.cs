using Pet2.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Auth
{
    public interface IUserRoleRep
    {
        Task<bool> Add(UserRole userRole, CancellationToken token = default);
    }
}
