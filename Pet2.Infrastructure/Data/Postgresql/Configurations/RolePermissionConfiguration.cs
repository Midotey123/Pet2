using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Pet2.Domain.Enums.Auth;
using Pet2.Domain.Models;
using Pet2.Infrastructure.Services.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Data.Postgresql.Configurations
{
    internal class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
    {
        private AuthorizationOptions authOptions;
        public RolePermissionConfiguration(IOptions<AuthorizationOptions> authOptions)
        {
            this.authOptions = authOptions.Value;
        }
        public void Configure(EntityTypeBuilder<RolePermission> builder)
        {
            builder.HasKey(rP => new { rP.RoleId, rP.PermissionId });


            var rolesPermissions = GetRolesPermissions();
            builder.HasData(rolesPermissions);
        }
        private List<RolePermission> GetRolesPermissions()
        {
            List<RolePermission> rolesPermissions = new List<RolePermission>();
            foreach(var rP in authOptions.RolePermissions)
            {
                var roleEnum = Enum.Parse<RoleEnum>(rP.Role);
                if (roleEnum == null)
                    throw new ArgumentException("Invalid authorizationOptions configs. RoleEnum with that name not exists!");
                foreach(var permission in rP.Permissions)
                {
                    var permissionEnum = Enum.Parse<PermissionEnum>(permission);
                    if (permissionEnum == null)
                        throw new ArgumentException("Invalid authorizationOptions configs. PermissionEnum with that name not exists!");
                    rolesPermissions.Add(RolePermission.Create((int)roleEnum, (int)permissionEnum));
                }
            }
            return rolesPermissions;
        }
    }
}
