using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Common;
using Zairo.Application.Entities.Support;

namespace Zairo.Infrastructure.Persistence;

public sealed class QueryDb : IQueryDb
{
    private readonly ZairoDbContext _db;
    public QueryDb(ZairoDbContext db) => _db = db;

    public IQueryable<SupportTicket> SupportTickets => _db.SupportTickets;
    public IQueryable<SupportTicketRating> SupportTicketRatings => _db.SupportTicketRatings;

    // 👉 implementación nueva
    public IQueryable<SupportCategory> SupportCategories => _db.SupportCategories;
}
