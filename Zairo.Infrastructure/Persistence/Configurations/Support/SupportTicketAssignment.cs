using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Support;

namespace Zairo.Infrastructure.Persistence.Configurations.Support;

public class SupportTicketAssignmentConfiguration : IEntityTypeConfiguration<SupportTicketAssignment>
{
    public void Configure(EntityTypeBuilder<SupportTicketAssignment> b)
    {
        b.ToTable("support_ticket_assignments");
        b.HasKey(x => x.Id);
        b.Property(x => x.Metodo).HasConversion<int>().IsRequired();
        b.Property(x => x.Justificacion).HasMaxLength(1000);
    }
}
