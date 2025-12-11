using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Support;

namespace Zairo.Infrastructure.Persistence.Configurations.Support;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> b)
    {
        b.ToTable("support_notifications");
        b.HasKey(x => x.Id);
        b.Property(x => x.Tipo).HasMaxLength(100).IsRequired();
        b.Property(x => x.Mensaje).HasMaxLength(1000).IsRequired();
        b.Property(x => x.Link).HasMaxLength(500);
        b.Property(x => x.Estado).HasConversion<int>().IsRequired();
    }
}
