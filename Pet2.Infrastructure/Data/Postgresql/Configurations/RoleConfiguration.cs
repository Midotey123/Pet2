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
    internal class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.HasIndex(r => r.Name).IsUnique();

            builder
                .HasMany<Permission>()
                .WithMany()
                .UsingEntity<RolePermission>();

            var rolesEnum = Enum.GetValues<RoleEnum>();
            var roles = rolesEnum.Select(r =>
            {
                var role = Role.Create((int)r, r.ToString());
                return role;
            });
            builder.HasData(roles);
        }
    }
}
