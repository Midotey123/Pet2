using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Domain.Models
{
    public class RolePermission
    {
        public int RoleId { get; private set; }
        public int PermissionId { get; private set; }
        private RolePermission(int roleId, int permissionId)
        {
            RoleId = roleId;
            PermissionId = permissionId;
        }
        public static RolePermission Create(int roleId, int permissionId)
            => new RolePermission(roleId, permissionId);
    }
}
