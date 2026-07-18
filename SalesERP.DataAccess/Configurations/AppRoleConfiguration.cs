using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.Configurations;

public class AppRoleConfiguration : IEntityTypeConfiguration<AppRole>
{
    public void Configure(
        EntityTypeBuilder<AppRole> builder)
    {
        builder.Property(x => x.Description)
            .HasMaxLength(200);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasQueryFilter(x => x.Status);

        builder.HasIndex(x => x.Status);
    }
}