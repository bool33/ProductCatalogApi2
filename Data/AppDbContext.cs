using Microsoft.EntityFrameworkCore;
using ProductCatalogApi2.Models;
using System.Collections.Generic;

namespace ProductCatalogApi2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
    }
}
