using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Support;

namespace Zairo.Application.Abstractions.Common;

public interface IQueryDb
{
    IQueryable<SupportTicket> SupportTickets { get; }
    IQueryable<SupportTicketRating> SupportTicketRatings { get; }

    // 👉 agrega esta línea
    IQueryable<SupportCategory> SupportCategories { get; }
}
