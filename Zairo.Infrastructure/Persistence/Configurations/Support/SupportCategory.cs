using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Support;

namespace Zairo.Infrastructure.Persistence.Configurations.Support;

public class SupportCategoryConfiguration : IEntityTypeConfiguration<SupportCategory>
{
    public void Configure(EntityTypeBuilder<SupportCategory> b)
    {
        b.ToTable("support_categories");
        b.HasKey(x => x.Id);
        b.Property(x => x.Nombre).HasMaxLength(150).IsRequired();

        b.HasOne(x => x.Sla)
         .WithMany()
         .HasForeignKey(x => x.SlaId)
         .OnDelete(DeleteBehavior.Restrict);

        // many-to-many con Tags
        b.HasMany(x => x.Tags)
         .WithMany(x => x.Categories)
         .UsingEntity(j =>
         {
             j.ToTable("support_category_tags");
         });

        // many-to-many con Especialidades
        b.HasMany(x => x.Especialidades)
         .WithMany(x => x.Categories)
         .UsingEntity(j =>
         {
             j.ToTable("support_category_specialties");
         });
    }
}
