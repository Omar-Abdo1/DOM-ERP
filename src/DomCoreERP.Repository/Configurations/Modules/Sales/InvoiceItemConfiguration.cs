using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Sales;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Sales;

public class InvoiceItemConfiguration : IEntityTypeConfiguration<InvoiceItem>
{
    public void Configure(EntityTypeBuilder<InvoiceItem> b)
    {
        b.HasKey(it => it.Id);
        
        // Snapshots — fixed at issuance, so size them generously
        b.Property(it => it.ProductName).HasMaxLength(200).IsRequired();
        b.Property(it => it.ProductCode).HasMaxLength(50);

        b.Property(it => it.UnitPrice).HasPrecision(18, 2);
        b.Property(it => it.LineTotal).HasPrecision(18, 2);

        // ── FK: InvoiceItem → Invoice ──
        // Note: this is already configured on InvoiceConfiguration (Cascade), but
        // it's harmless to be explicit here — it makes this file's behavior obvious.
        b.HasOne(it => it.Invoice)
            .WithMany(i => i.Items)
            .HasForeignKey(it => it.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);
        

        // ── Indexes ──
        b.HasIndex(it => it.InvoiceId);   // load items of an invoice
        b.HasIndex(it => it.ProductId);   // "how many times was this product sold?"
        
        // CompanyId
        b.Property(x => x.CompanyId).IsRequired();

// Per-line discount/tax
        b.Property(x => x.DiscountType).IsRequired().HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.DiscountValue).HasPrecision(18, 4).IsRequired();
        b.Property(x => x.DiscountAmount).HasPrecision(18, 2).IsRequired();
        b.Property(x => x.TaxRate).HasPrecision(8, 4).IsRequired();
        b.Property(x => x.TaxAmount).HasPrecision(18, 2).IsRequired();
        b.Property(x => x.LineSubtotal).HasPrecision(18, 2).IsRequired();
        b.Property(x => x.LineTaxable).HasPrecision(18, 2).IsRequired();

// FK to Invoice (composite)
        b.HasOne(x => x.Invoice)
            .WithMany(i => i.Items)
            .HasForeignKey(x => new { x.CompanyId, x.InvoiceId })
            .HasPrincipalKey(i => new { i.CompanyId, i.Id })
            .OnDelete(DeleteBehavior.Cascade);

// FK to Product (composite)
        b.HasOne(x => x.Product)
            .WithMany(p=>p.InvoiceItems)
            .HasForeignKey(x => new { x.CompanyId, x.ProductId })
            .HasPrincipalKey(p => new { p.CompanyId, p.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
        b.HasIndex(x => new { x.CompanyId, x.InvoiceId });
    }
}