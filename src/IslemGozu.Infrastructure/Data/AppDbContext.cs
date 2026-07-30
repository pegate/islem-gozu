using IslemGozu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IslemGozu.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<TransactionAiVerdict> TransactionAiVerdicts => Set<TransactionAiVerdict>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>()
            .HasIndex(t => new { t.CardNumber, t.TransactionDate });

        modelBuilder.Entity<TransactionAiVerdict>()
            .HasIndex(v => v.TransactionId)
            .IsUnique();
    }
}