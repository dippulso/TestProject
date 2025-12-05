using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace TestProject
{
    public class InfoContext : DbContext
    {
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<DetailedGroup> DetailedGroups { get; set; } = null!;
        public DbSet<Models> Groups { get; set; } = null!;
        public InfoContext(DbContextOptions<InfoContext> options)
            : base(options)
        {
            Database.EnsureCreated();   
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasKey(x => x.Id);
            modelBuilder.Entity<DetailedGroup>().HasKey(x => x.Id);
            modelBuilder.Entity<Models>().HasKey(x => x.Id);
        }
    }
}
