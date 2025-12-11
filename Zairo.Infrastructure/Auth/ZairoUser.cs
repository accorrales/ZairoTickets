using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Infrastructure.Auth;

public class ZairoUser : IdentityUser<Guid>
{
    // Campos extra que quieras después (Nombre, Apellidos, etc.)
}
