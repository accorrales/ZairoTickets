using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Entities.Support;

public class UserSpecialty
{
    public Guid UserId { get; set; }         // ZairoUser.Id
    public Guid SpecialtyId { get; set; }    // TechSpecialty.Id

    // navegación (sin dependencia a Infra Auth en Application)
    public TechSpecialty Specialty { get; set; } = default!;
}

