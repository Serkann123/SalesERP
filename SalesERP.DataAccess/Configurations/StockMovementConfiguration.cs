using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.Configurations
{
    public class StockMovementConfiguration : BaseEntityConfiguration<StockMovement>
    {
        public override void Configure(EntityTypeBuilder<StockMovement> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.MovementType)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.Quantity).IsRequired();
            builder.Property(x => x.Date).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500).IsRequired();

            builder.HasOne(x => x.Product)
                .WithMany(x => x.StockMovements)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ProductEntry)
                .WithMany(x => x.StockMovements)
                .HasForeignKey(x => x.ProductEntryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Order)
                .WithMany(x => x.StockMovements)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.ProductId, x.Date });
            builder.HasIndex(x => x.ProductEntryId);
            builder.HasIndex(x => x.OrderId);
        }
    }
}
