using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Domain.Models
{
    public class UserRole
    {
        public int UserId { get; private set; }
        public int RoleId { get; private set; }
        private UserRole(int userId, int roleId)
        {
            UserId = userId;
            RoleId = roleId;
        }
        public static UserRole Create(int userId, int roleId)
            => new UserRole(userId, roleId);
    }
}
