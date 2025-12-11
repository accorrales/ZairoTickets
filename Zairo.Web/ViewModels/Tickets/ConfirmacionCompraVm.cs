namespace Zairo.Web.ViewModels.Tickets
{
    public class ConfirmacionCompraVm
    {
        public string EventoNombre { get; set; } = default!;
        public DateTimeOffset EventoFecha { get; set; }

        public string TierNombre { get; set; } = default!;
        public decimal PrecioUnitario { get; set; }

        public int Cantidad { get; set; }
        public decimal Total => PrecioUnitario * Cantidad;
    }
}
