using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Support;
using Zairo.Application.Entities.Support;
using Zairo.Infrastructure.Persistence;

namespace Zairo.Infrastructure.Repositories.Support;

// ===== Categorías / SLA / Tags / Especialidades =====
public sealed class SupportCategoryReadRepository : ISupportCategoryReadRepository
{
    private readonly ZairoDbContext _db;
    public SupportCategoryReadRepository(ZairoDbContext db) => _db = db;

    public Task<List<SupportCategory>> GetAllAsync(CancellationToken ct = default) =>
        _db.SupportCategories
           .AsNoTracking()
           .Include(c => c.Sla)
           .ToListAsync(ct);

    public Task<SupportCategory?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.SupportCategories
           .Include(c => c.Sla)
           .Include(c => c.Tags)
           .Include(c => c.Especialidades)
           .FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<Sla?> GetSlaByCategoryIdAsync(Guid categoryId, CancellationToken ct = default)
        => (await _db.SupportCategories.AsNoTracking()
                .Include(c => c.Sla)
                .FirstOrDefaultAsync(c => c.Id == categoryId, ct))?.Sla;

    public async Task<List<TechSpecialty>> GetSpecialtiesByCategoryAsync(Guid categoryId, CancellationToken ct = default)
        => await _db.SupportCategories.AsNoTracking()
            .Where(c => c.Id == categoryId)
            .SelectMany(c => c.Especialidades)
            .ToListAsync(ct);

    public Task<List<SupportTag>> SearchTagsAsync(string? term, CancellationToken ct = default)
    {
        term = term?.Trim();
        var q = _db.SupportTags.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(term))
            q = q.Where(t => EF.Functions.ILike(t.Nombre, $"%{term}%"));
        return q.OrderBy(t => t.Nombre).ToListAsync(ct);
    }
}

// ===== Especialidades de usuario y carga =====
public sealed class SpecialtyReadRepository : ISpecialtyReadRepository
{
    private readonly ZairoDbContext _db;
    public SpecialtyReadRepository(ZairoDbContext db) => _db = db;

    public async Task<List<TechSpecialty>> GetUserSpecialtiesAsync(Guid userId, CancellationToken ct = default)
        => await _db.UserSpecialties.AsNoTracking()
               .Where(us => us.UserId == userId)
               .Select(us => us.Specialty)
               .ToListAsync(ct);

    public Task<int> GetOpenAssignmentsCountAsync(Guid userId, CancellationToken ct = default)
        => _db.SupportTicketAssignments.AsNoTracking()
              .CountAsync(a => a.TecnicoId == userId, ct);
}

// ===== Tickets (read) =====
public sealed class TicketReadRepository : ITicketReadRepository
{
    private readonly ZairoDbContext _db;
    public TicketReadRepository(ZairoDbContext db) => _db = db;

    public Task<SupportTicket?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.SupportTickets
           .Include(t => t.Categoria).ThenInclude(c => c.Sla)
           .Include(t => t.Valoracion)                              // <-- valoración 1:1
           .Include(t => t.Asignaciones)
           .Include(t => t.Historial).ThenInclude(h => h.Adjuntos)  // <-- adjuntos por historial
           .Include(t => t.Adjuntos)                                 // (si también los usas a nivel ticket)
           .FirstOrDefaultAsync(t => t.Id == id, ct);

    public Task<List<SupportTicket>> ListForClientAsync(Guid clientId, CancellationToken ct = default) =>
        _db.SupportTickets.AsNoTracking()
           .Where(t => t.ClienteId == clientId)
           .Include(t => t.Categoria)
           .OrderByDescending(t => t.FechaCreacion)
           .ToListAsync(ct);

    public Task<List<SupportTicket>> ListForTechAsync(Guid techId, CancellationToken ct = default) =>
        _db.SupportTickets.AsNoTracking()
           .Where(t => t.Asignaciones.Any(a => a.TecnicoId == techId))
           .Include(t => t.Categoria)
           .OrderByDescending(t => t.FechaCreacion)
           .ToListAsync(ct);

    public Task<List<SupportTicket>> ListAllAsync(CancellationToken ct = default) =>
        _db.SupportTickets.AsNoTracking()
           .Include(t => t.Categoria)
           .OrderByDescending(t => t.FechaCreacion)
           .ToListAsync(ct);

    public Task<List<SupportTicket>> ListPendingUnassignedAsync(CancellationToken ct = default) =>
        _db.SupportTickets.AsNoTracking()
           .Where(t => t.Estado == SupportTicketStatus.Pendiente && !t.Asignaciones.Any())
           .Include(t => t.Categoria).ThenInclude(c => c.Sla)
           .OrderBy(t => t.SlaResolucionDeadline)
           .ToListAsync(ct);

    public Task<List<SupportTicket>> ListAssignedAsync(CancellationToken ct = default) =>
        _db.SupportTickets.AsNoTracking()
           .Where(t => t.Asignaciones.Any() && t.Estado != SupportTicketStatus.Cerrado)
           .Include(t => t.Categoria)
           .Include(t => t.Asignaciones)
           .OrderBy(t => t.SlaResolucionDeadline)
           .ToListAsync(ct);

    public Task<List<SupportTicket>> ListAssignedForTechAsync(Guid techId, CancellationToken ct = default) =>
        _db.SupportTickets.AsNoTracking()
           .Where(t => t.Asignaciones.Any(a => a.TecnicoId == techId) && t.Estado != SupportTicketStatus.Cerrado)
           .Include(t => t.Categoria)
           .Include(t => t.Asignaciones)
           .OrderBy(t => t.SlaResolucionDeadline)
           .ToListAsync(ct);
}

// ===== Tickets (write) =====
public sealed class TicketWriteRepository : ITicketWriteRepository
{
    private readonly ZairoDbContext _db;
    public TicketWriteRepository(ZairoDbContext db) => _db = db;

    public async Task AddAsync(SupportTicket t, CancellationToken ct = default)
        => await _db.SupportTickets.AddAsync(t, ct);

    public Task UpdateAsync(SupportTicket t, CancellationToken ct = default)
    {
        _db.SupportTickets.Update(t);
        return Task.CompletedTask;
    }

    public async Task AddHistoryAsync(SupportTicketHistory h, CancellationToken ct = default)
        => await _db.SupportTicketHistory.AddAsync(h, ct);

    public async Task AddAttachmentAsync(SupportTicketAttachment a, CancellationToken ct = default)
        => await _db.SupportTicketAttachments.AddAsync(a, ct);

    public async Task AddAssignmentAsync(SupportTicketAssignment a, CancellationToken ct = default)
        => await _db.SupportTicketAssignments.AddAsync(a, ct);

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}

// ===== Notificaciones =====
public sealed class NotificationWriteRepository : INotificationWriteRepository
{
    private readonly ZairoDbContext _db;
    public NotificationWriteRepository(ZairoDbContext db) => _db = db;

    public async Task AddAsync(Notification n, CancellationToken ct = default)
        => await _db.Notifications.AddAsync(n, ct);

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
public sealed class NotificationReadRepository : INotificationReadRepository
{
    private readonly ZairoDbContext _db;
    public NotificationReadRepository(ZairoDbContext db) => _db = db;

    public Task<List<Notification>> ListForUserAsync(Guid userId, bool onlyPending, CancellationToken ct = default)
    {
        var q = _db.Notifications.AsNoTracking()
                .Where(n => n.UsuarioId == userId)
                .OrderByDescending(n => n.Fecha);
        if (onlyPending) q = q.Where(n => n.Estado == NotificationState.Pendiente)
                              .OrderByDescending(n => n.Fecha);
        return q.ToListAsync(ct);
    }

    public Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Notifications.FirstOrDefaultAsync(n => n.Id == id, ct);
}
public sealed class RatingReadRepository : IRatingReadRepository
{
    private readonly ZairoDbContext _db;
    public RatingReadRepository(ZairoDbContext db) => _db = db;

    public Task<SupportTicketRating?> GetByTicketIdAsync(Guid ticketId, CancellationToken ct = default) =>
        _db.SupportTicketRatings.AsNoTracking().FirstOrDefaultAsync(r => r.TicketId == ticketId, ct);
}

public sealed class RatingWriteRepository : IRatingWriteRepository
{
    private readonly ZairoDbContext _db;
    public RatingWriteRepository(ZairoDbContext db) => _db = db;

    public Task AddAsync(SupportTicketRating r, CancellationToken ct = default) =>
        _db.SupportTicketRatings.AddAsync(r, ct).AsTask();

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _db.SaveChangesAsync(ct);
}
