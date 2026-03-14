using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LoanManagement.API.Models;

namespace LoanManagement.API.Data.Configurations;

public class LoanApplicationConfiguration : IEntityTypeConfiguration<LoanApplication>
{
    public void Configure(EntityTypeBuilder<LoanApplication> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Plafon)
            .IsRequired()
            .HasColumnType("numeric(18,2)");

        builder.Property(e => e.Bunga)
            .IsRequired()
            .HasColumnType("decimal(5,2)");

        builder.Property(e => e.Tenor)
            .IsRequired();

        builder.Property(e => e.Angsuran)
            .HasColumnType("numeric(18,2)");

        builder.HasOne(e => e.User)
            .WithMany(u => u.LoanApplications)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => e.Plafon)
            .HasDatabaseName("idx_pengajuan_kredit_plafon");
        
        builder.HasIndex(e => e.Tenor)
            .HasDatabaseName("idx_pengajuan_kredit_tenor");
    }
}