using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Abstractions;
public interface IDateTime
{
    DateTimeOffset UtcNow { get; }
}
