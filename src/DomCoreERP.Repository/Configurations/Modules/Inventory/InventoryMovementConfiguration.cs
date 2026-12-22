using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Inventory;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Inventory;

public class InventoryMovementConfiguration : IEntityTypeConfiguration<InventoryMovement>
{
    public void Configure(EntityTypeBuilder<InventoryMovement> b)
    {
        b.HasKey(m => m.Id);


        b.Property(m => m.ReferenceType).HasMaxLength(50);
        b.Property(m => m.Notes).HasMaxLength(500);
        b.Property(m => m.MovementType).HasMaxLength(50).IsRequired();

        // ── FKs ──
        b.HasOne(m => m.Company)
            .WithMany(c => c.InventoryMovements)
            .HasForeignKey(m => m.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(m => m.Product)
            .WithMany(p => p.InventoryMovements)
            .HasForeignKey(m => new { m.CompanyId, m.ProductId })
            .HasPrincipalKey(p => new { p.CompanyId, p.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(m => m.CreatedByUser)
            .WithMany()
            .HasForeignKey(m => m.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // ── Indexes ──
        b.HasIndex(m => new { m.CompanyId, m.CreatedAt });   // company's recent movements
        b.HasIndex(m => new { m.ProductId, m.CreatedAt });   // product's history
        // "find all movements from invoice X"
        b.HasIndex(m => new { m.ReferenceType, m.ReferenceId });
        
        b.HasOne(m => m.Warehouse)
            .WithMany()
            .HasForeignKey(m => new { m.CompanyId, m.WarehouseId })
            .HasPrincipalKey(x => new { x.CompanyId, x.Id })
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        b.HasOne(m => m.Branch)
            .WithMany()
            .HasForeignKey(m => new { m.CompanyId, m.BranchId })
            .HasPrincipalKey(x => new { x.CompanyId, x.Id })
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        b.HasIndex(x => new { x.CompanyId, x.WarehouseId });
    }
}