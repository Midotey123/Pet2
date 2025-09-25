using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pet2.Domain.Enums.Auth;
using Pet2.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Data.Postgresql.Configurations
{
    internal class PermissionConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            builder.HasIndex(p => p.Name).IsUnique();

            var permissionsEnum = Enum.GetValues<PermissionEnum>();
            var permissions = permissionsEnum.Select(p =>
            {
                var permission = Permission.Create((int)p, p.ToString());
                return permission;
            });
            builder.HasData(permissions);
        }
    }
}
