using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Support;

namespace Zairo.Infrastructure.Persistence.Configurations.Support;

public class SupportTicketConfiguration : IEntityTypeConfiguration<SupportTicket>
{
    public void Configure(EntityTypeBuilder<SupportTicket> b)
    {
        b.ToTable("support_tickets");
        b.HasKey(x => x.Id);

        b.Property(x => x.Titulo).HasMaxLength(200).IsRequired();
        b.Property(x => x.Descripcion).HasMaxLength(4000).IsRequired();

        b.Property(x => x.Prioridad).HasConversion<int>().IsRequired();
        b.Property(x => x.Estado).HasConversion<int>().IsRequired();

        b.HasOne(x => x.Categoria)
         .WithMany()
         .HasForeignKey(x => x.CategoriaId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasMany(x => x.Historial)
         .WithOne(h => h.Ticket)
         .HasForeignKey(h => h.TicketId)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasMany(x => x.Asignaciones)
         .WithOne(a => a.Ticket)
         .HasForeignKey(a => a.TicketId)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasMany(x => x.Adjuntos)
         .WithOne(a => a.Ticket)
         .HasForeignKey(a => a.TicketId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}
