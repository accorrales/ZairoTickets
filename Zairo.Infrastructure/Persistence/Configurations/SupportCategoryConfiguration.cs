using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zairo.Application.Entities.Support;

namespace Zairo.Infrastructure.Persistence.Configurations;

public class SupportCategoryConfiguration : IEntityTypeConfiguration<SupportCategory>
{
    public void Configure(EntityTypeBuilder<SupportCategory> b)
    {
        b.ToTable("support_categories");

        b.HasKey(x => x.Id);
        b.Property(x => x.Nombre).IsRequired().HasMaxLength(120);
        b.Property(x => x.Descripcion).HasMaxLength(1000);
        b.Property(x => x.Activo).HasDefaultValue(true);

        b.HasOne(x => x.Sla)
            .WithMany()
            .HasForeignKey(x => x.SlaId)
            .OnDelete(DeleteBehavior.SetNull);

        // índices útiles
        b.HasIndex(x => x.Nombre).HasDatabaseName("ix_supportcat_nombre");
    }
}