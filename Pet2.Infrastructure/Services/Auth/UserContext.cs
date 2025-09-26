using Microsoft.AspNetCore.Http;
using Pet2.UseCase.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Services.Auth
{
    public class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
    {
        public int UserId => int.Parse(httpContextAccessor
            .HttpContext?
            .User
            //.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new ArgumentException("User not authorized"));
            .FindFirstValue("userId") ?? throw new ArgumentException("User not authorized"));

        public string UserEmail => httpContextAccessor
            .HttpContext?
            .User
            //.FindFirstValue(ClaimTypes.Email) ?? throw new ArgumentException("User not authorized");
            .FindFirstValue("userEmail") ?? throw new ArgumentException("User not authorized");
    }
}
