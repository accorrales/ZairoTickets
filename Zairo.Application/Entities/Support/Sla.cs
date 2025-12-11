using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Entities.Support;

public class Sla
{
    public Guid Id { get; set; }
    public int HorasRespuesta { get; set; }
    public int HorasResolucion { get; set; }
    public bool Activo { get; set; }
}