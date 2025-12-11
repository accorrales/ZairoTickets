using Zairo.Application.Entities.Events;

namespace Zairo.Web.ViewModels.Events;

public class PublicTierVm
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = default!;
    public decimal Precio { get; set; }
    public int Cupo { get; set; }
    public int Vendidos { get; set; }
    public TierEstado Estado { get; set; }
    public DateTimeOffset? Abre { get; set; }
    public DateTimeOffset? Cierra { get; set; }

    /// <summary>
    /// Indica si el cliente puede comprar en este tier (estado, fechas, cupo).
    /// </summary>
    public bool Disponible { get; set; }
}

public class PublicEventVm
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public string ImagenUrl { get; set; } = string.Empty;
    public DateTimeOffset FechaInicio { get; set; }
    public DateTimeOffset FechaFin { get; set; }
    public string UbicacionPublica { get; set; } = default!;
    public bool Es18Mas { get; set; }
    public bool EsU18 { get; set; }

    public List<PublicTierVm> Tiers { get; set; } = new();
}
