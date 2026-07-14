using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesERP.Entity.Concrete;
using SalesERP.Entity.Enum;

namespace SalesERP.DataAccess.Configurations
{
    public class CustomerConfiguration : BaseEntityConfiguration<Customer>
    {
        public override void Configure(EntityTypeBuilder<Customer> builder)
        {
            base.Configure(builder);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Phone)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasIndex(c => c.Phone)
                .IsUnique();

            builder.Property(c => c.Address)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(c => c.City)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(c => c.District)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.CustomerType)
                .IsRequired()
                .HasConversion<int>()
                .HasDefaultValue(CustomerTypeEnum.Other);
        }
    }
}