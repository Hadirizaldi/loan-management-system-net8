using Microsoft.EntityFrameworkCore;
using Skyworx.API.Models;

namespace Skyworx.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<LoanApplication> LoanApplications {get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LoanApplication>(entity => 
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.Plafon)
                .HasDatabaseName("idx_pengajuan_kredit_plafon");

            entity.HasIndex(e => e.Tenor)
                .HasDatabaseName("idx_pengajuan_kredit_tenor");
        });
    }
}