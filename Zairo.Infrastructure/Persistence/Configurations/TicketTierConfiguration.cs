using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zairo.Application.Entities.Events;

namespace Zairo.Infrastructure.Persistence.Configurations;

public class TicketTierConfiguration : IEntityTypeConfiguration<TicketTier>
{
    public void Configure(EntityTypeBuilder<TicketTier> b)
    {
        b.ToTable("ticket_tiers");
        b.HasKey(x => x.Id);

        b.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
        b.Property(x => x.Precio).HasColumnType("numeric(12,2)"); // PG numeric
        b.Property(x => x.Cupo).IsRequired();
        b.Property(x => x.Vendidos).HasDefaultValue(0);
        b.Property(x => x.Estado).HasConversion<int>(); // guarda enum como int
        b.Property(x => x.Orden).HasDefaultValue(1);
    }
}