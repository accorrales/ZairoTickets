using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zairo.Application.Entities.Events;

namespace Zairo.Infrastructure.Persistence.Configurations;

public class EventoConfiguration : IEntityTypeConfiguration<Evento>
{
    public void Configure(EntityTypeBuilder<Evento> b)
    {
        b.ToTable("eventos");
        b.HasKey(x => x.Id);

        b.Property(x => x.Nombre).HasMaxLength(200).IsRequired();
        b.Property(x => x.Slug).HasMaxLength(200).IsRequired();

        b.HasIndex(x => x.Slug).IsUnique();

        b.Property(x => x.UbicacionPublica).HasMaxLength(300);
        b.Property(x => x.UbicacionSecreta).HasMaxLength(300);

        b.Property(x => x.Aforo).IsRequired();
        b.Property(x => x.Activo).HasDefaultValue(true);
        b.Property(x => x.ImagenUrl).HasMaxLength(500);

        b.HasMany(x => x.Tiers)
         .WithOne(t => t.Evento)
         .HasForeignKey(t => t.EventoId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}

