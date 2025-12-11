using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Events;

namespace Zairo.Application.Abstractions.Repositories;

public interface IEventoReadRepository
{
    /// <summary>
    /// Lista todos los eventos (usaremos filtros en handlers si hace falta).
    /// </summary>
    Task<List<Evento>> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Trae un evento por Id (o null si no existe).
    /// </summary>
    Task<Evento?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Valida si existe otro evento con el mismo slug.
    /// </summary>
    Task<bool> SlugExistsAsync(string slug, Guid? exceptId = null, CancellationToken ct = default);
}
