using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace Loan.Storage;

public class DbLoanContext : DbContext
{
    public DbLoanContext() { }    
    public DbLoanContext(DbContextOptions options) : base(options) { }
    
    public DbSet<Entities.Loan> Loans { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //IEntityTypeConfiguration EFTableConfig
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}