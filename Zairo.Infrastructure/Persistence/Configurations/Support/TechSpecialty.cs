using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Support;

namespace Zairo.Infrastructure.Persistence.Configurations.Support;

public class TechSpecialtyConfiguration : IEntityTypeConfiguration<TechSpecialty>
{
    public void Configure(EntityTypeBuilder<TechSpecialty> b)
    {
        b.ToTable("support_specialties");
        b.HasKey(x => x.Id);
        b.Property(x => x.Nombre).HasMaxLength(120).IsRequired();
    }
}
