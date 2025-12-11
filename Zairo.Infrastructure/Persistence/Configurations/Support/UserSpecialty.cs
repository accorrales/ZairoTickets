using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Support;

namespace Zairo.Infrastructure.Persistence.Configurations.Support;

public class UserSpecialtyConfiguration : IEntityTypeConfiguration<UserSpecialty>
{
    public void Configure(EntityTypeBuilder<UserSpecialty> b)
    {
        b.ToTable("support_user_specialties");
        b.HasKey(x => new { x.UserId, x.SpecialtyId });

        b.HasOne(x => x.Specialty)
         .WithMany(s => s.Users)
         .HasForeignKey(x => x.SpecialtyId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}
