using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Support;

namespace Zairo.Infrastructure.Persistence.Configurations.Support;

public class SupportTicketHistoryConfiguration : IEntityTypeConfiguration<SupportTicketHistory>
{
    public void Configure(EntityTypeBuilder<SupportTicketHistory> b)
    {
        b.ToTable("support_ticket_history");
        b.HasKey(x => x.Id);
        b.Property(x => x.Observacion).HasMaxLength(2000);
        b.Property(x => x.Estado).HasConversion<int>().IsRequired();

        b.HasMany(x => x.Adjuntos)
         .WithOne(a => a.History)
         .HasForeignKey(a => a.HistoryId)
         .OnDelete(DeleteBehavior.SetNull);
    }
}
