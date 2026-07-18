using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SalesERP.DataAccess.Configurations;

public class IdentityUserRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<int>>
{
    public void Configure(
        EntityTypeBuilder<IdentityUserRole<int>> builder)
    {
        builder.HasIndex(x => x.UserId)
            .IsUnique();
    }
}