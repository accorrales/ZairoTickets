using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Events;

namespace Zairo.Application.Abstractions.Repositories;

public interface ITierReadRepository
{
    /// Lista todos los tiers de un evento (ordenados por Orden).
    Task<List<TicketTier>> GetByEventoAsync(Guid eventoId, CancellationToken ct = default);

    /// Obtiene un tier por Id.
    Task<TicketTier?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// ¿Existe algún tier Abierto para el evento? (excluyendo uno opcional).
    Task<bool> ExistsOpenInEventoAsync(Guid eventoId, Guid? exceptTierId = null, CancellationToken ct = default);
}

public interface ITierWriteRepository
{
    Task AddAsync(TicketTier tier, CancellationToken ct = default);
    Task UpdateAsync(TicketTier tier, CancellationToken ct = default);
    Task DeleteAsync(TicketTier tier, CancellationToken ct = default);

    /// Guardar cambios.
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
