using EstoqueService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EstoqueService.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Produto> Produtos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Produto>()
                .Property(p => p.RowVersion)
                .IsRowVersion();
        }
    }
}
