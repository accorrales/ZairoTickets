using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Support;

namespace Zairo.Application.Abstractions.Support;

// Categorías, SLA, tags y especialidades
public interface ISupportCategoryReadRepository
{
    Task<List<SupportCategory>> GetAllAsync(CancellationToken ct = default);
    Task<SupportCategory?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Sla?> GetSlaByCategoryIdAsync(Guid categoryId, CancellationToken ct = default);
    Task<List<TechSpecialty>> GetSpecialtiesByCategoryAsync(Guid categoryId, CancellationToken ct = default);
    Task<List<SupportTag>> SearchTagsAsync(string? term, CancellationToken ct = default);
}

// Especialidades y carga de técnicos
public interface ISpecialtyReadRepository
{
    Task<List<TechSpecialty>> GetUserSpecialtiesAsync(Guid userId, CancellationToken ct = default);
    Task<int> GetOpenAssignmentsCountAsync(Guid userId, CancellationToken ct = default);
}

// Tickets
public interface ITicketReadRepository
{
    Task<SupportTicket?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<SupportTicket>> ListForClientAsync(Guid clientId, CancellationToken ct = default);
    Task<List<SupportTicket>> ListForTechAsync(Guid techId, CancellationToken ct = default);
    Task<List<SupportTicket>> ListAllAsync(CancellationToken ct = default);
    Task<List<SupportTicket>> ListPendingUnassignedAsync(CancellationToken ct = default);
    Task<List<SupportTicket>> ListAssignedAsync(CancellationToken ct = default);
    Task<List<SupportTicket>> ListAssignedForTechAsync(Guid techId, CancellationToken ct = default);
}

public interface ITicketWriteRepository
{
    Task AddAsync(SupportTicket t, CancellationToken ct = default);
    Task UpdateAsync(SupportTicket t, CancellationToken ct = default);
    Task AddHistoryAsync(SupportTicketHistory h, CancellationToken ct = default);
    Task AddAttachmentAsync(SupportTicketAttachment a, CancellationToken ct = default);
    Task AddAssignmentAsync(SupportTicketAssignment a, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

// Notificaciones
public interface INotificationWriteRepository
{
    Task AddAsync(Notification n, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
public interface INotificationReadRepository
{
    Task<List<Notification>> ListForUserAsync(Guid userId, bool onlyPending, CancellationToken ct = default);
    Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct = default);
}
public interface IRatingReadRepository
{
    Task<SupportTicketRating?> GetByTicketIdAsync(Guid ticketId, CancellationToken ct = default);
}

public interface IRatingWriteRepository
{
    Task AddAsync(SupportTicketRating r, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

