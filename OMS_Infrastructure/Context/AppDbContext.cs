using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace OMS_Infrastructure.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<OMS_Domain.Entities.Product> Products { get; set; } = null!;
        public DbSet<OMS_Domain.Entities.User> Users { get; set; } = null!;
        public DbSet<OMS_Domain.Entities.Order> Orders { get; set; } = null!;
        public DbSet<OMS_Domain.Entities.OrderItem> OrderItems { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        }
    }
}
