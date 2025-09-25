using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pet2.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Data.Postgresql.Configurations
{
    internal class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasIndex(u => u.Email).IsUnique();
            builder.HasIndex(u => u.Username).IsUnique();

            builder
                .HasMany<Order>()
                .WithOne()
                .HasForeignKey(o => o.UserId)
                .IsRequired();

            builder
                .HasMany<Role>()
                .WithMany()
                .UsingEntity<UserRole>();

            builder.Property<uint>("Version").IsRowVersion();
        }
    }
}
