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
    internal class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder
                .HasMany<Product>()
                .WithMany()
                .UsingEntity<OrderProduct>(
                r => r.HasOne<Product>().WithMany().HasForeignKey(oP => oP.ProductId).IsRequired(),
                l => l.HasOne<Order>().WithMany().HasForeignKey(oP => oP.OrderId).IsRequired());
        }
    }
}
