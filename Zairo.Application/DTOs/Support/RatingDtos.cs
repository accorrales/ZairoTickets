using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.DTOs.Support;

public class SupportRatingCreateDto
{
    public Guid TicketId { get; set; }
    public int Puntaje { get; set; }           // 1..5
    public string? Comentario { get; set; }    // opcional
}