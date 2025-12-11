using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Entities.Support;

public class TechSpecialty
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = default!;

    public ICollection<SupportCategory> Categories { get; set; } = new List<SupportCategory>();
    public ICollection<UserSpecialty> Users { get; set; } = new List<UserSpecialty>();
}

