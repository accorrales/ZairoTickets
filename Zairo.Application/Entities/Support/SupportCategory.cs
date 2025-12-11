using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Entities.Support;

public class SupportCategory
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = default!;
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;

    public Guid? SlaId { get; set; }
    public Sla? Sla { get; set; }

    public ICollection<SupportTag> Tags { get; set; } = new List<SupportTag>();
    public ICollection<TechSpecialty> Especialidades { get; set; } = new List<TechSpecialty>();
}

