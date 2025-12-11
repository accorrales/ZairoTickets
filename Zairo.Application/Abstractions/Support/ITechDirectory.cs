using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Abstractions.Support;

public record TechInfo(Guid Id, string Display);

public interface ITechDirectory
{
    /// Lista de técnicos (usuarios en rol "Tecnico")
    Task<List<TechInfo>> GetTechniciansAsync(CancellationToken ct = default);
}
