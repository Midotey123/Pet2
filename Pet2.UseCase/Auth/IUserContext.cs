using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Auth
{
    public interface IUserContext
    {
        int UserId { get; }
        string UserEmail { get; }
    }
}
