using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Events;

namespace Zairo.Application.Abstractions.Repositories;

public interface IEventoWriteRepository
{
    Task AddAsync(Evento entity, CancellationToken ct = default);
    Task UpdateAsync(Evento entity, CancellationToken ct = default);
    Task DeleteAsync(Evento entity, CancellationToken ct = default);

    /// <summary>
    /// Guarda los cambios pendientes en la unidad de trabajo.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
