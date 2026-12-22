using DomCoreERP.Core.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Core;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> b)
    {
        b.HasKey(c => c.Id);
        
        b.Property(x => x.CustomFields).HasColumnType("jsonb");
        
        b.Property(c => c.Name).HasMaxLength(200).IsRequired();
        b.Property(c => c.Phone).HasMaxLength(30).IsRequired();
        b.Property(c => c.Email).HasMaxLength(200);
        b.Property(c => c.Address).HasMaxLength(500);
        b.Property(c => c.Notes).HasMaxLength(2000);
        b.Property(c => c.IsActive).HasDefaultValue(true);

        // ── FK: Customer → Company ──
        b.HasOne(c => c.Company)
            .WithMany(co => co.Customers)
            .HasForeignKey(c => c.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        // ── Filter indexes ──
        b.HasIndex(c => new { c.CompanyId, c.IsActive });
        b.HasIndex(c => new { c.CompanyId, c.Name });    // search by name
        b.HasIndex(c => new { c.CompanyId, c.Phone });   // search by phone
        
        b.Property(x => x.Code).HasMaxLength(50);
        b.HasIndex(x => new { x.CompanyId, x.Code })
            .IsUnique()
            .HasFilter("\"Code\" IS NOT NULL");
        
        // Required as the principal key for Invoices.(CompanyId, CustomerId)
        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
    }
}