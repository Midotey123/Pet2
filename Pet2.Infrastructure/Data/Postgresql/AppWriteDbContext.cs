using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Pet2.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Data.Postgresql
{
    public class AppWriteDbContext : DbContext
    {
        private readonly IConfiguration configuration;
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Order> Orders { get; set; }
        //public DbSet<Role> Roles { get; set; }
        //public DbSet<Permission> Permissions { get; set; }
        public AppWriteDbContext(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
    }
}
