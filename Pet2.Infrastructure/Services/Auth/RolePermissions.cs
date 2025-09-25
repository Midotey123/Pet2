using Pet2.Domain.Enums.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Services.Auth
{
    public class RolePermissions
    {
        public string Role { get; set; }
        public string[] Permissions { get; set; } = [];
    }
}
