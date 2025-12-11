using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zairo.Application.Entities.Support;

namespace Zairo.Infrastructure.Persistence.Configurations;

public class SlaConfiguration : IEntityTypeConfiguration<Sla>
{
    public void Configure(EntityTypeBuilder<Sla> b)
    {
        b.ToTable("slas");
        b.HasKey(x => x.Id);
        b.Property(x => x.HorasRespuesta).IsRequired();
        b.Property(x => x.HorasResolucion).IsRequired();
        b.Property(x => x.Activo).HasDefaultValue(true);
    }
}
