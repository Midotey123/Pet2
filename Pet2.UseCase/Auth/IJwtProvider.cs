using Pet2.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Auth
{
    public interface IJwtProvider
    {
        string GenerateToken(User user);
    }
}
