using SQLite;
using TableAttribute = SQLite.TableAttribute;

namespace Taller___Semana_13
{
    [Table("Facturas")]
    public class Factura
    {
        public const decimal MontoMinimoDescuento = 50m;
        public const decimal PorcentajeDescuento = 0.05m;
        public const decimal PorcentajeIva = 0.15m;

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string NumeroFactura { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public decimal Subtotal { get; set; }

        // Actividad 2: valor en dólares del descuento aplicado (0 si no hubo).
        public decimal Descuento { get; set; }

        public decimal Impuesto { get; set; }
        public decimal Total { get; set; }

        public static bool PermiteDescuento(decimal subtotal) => subtotal > MontoMinimoDescuento;

        // El descuento es opcional: solo se aplica si se solicita y el subtotal supera $50.
        // El IVA se calcula sobre el subtotal ya descontado.
        public void Calcular(decimal subtotal, bool aplicarDescuento)
        {
            Subtotal = subtotal;
            Descuento = aplicarDescuento && PermiteDescuento(subtotal)
                ? Redondear(subtotal * PorcentajeDescuento)
                : 0m;
            Impuesto = Redondear((Subtotal - Descuento) * PorcentajeIva);
            Total = Subtotal - Descuento + Impuesto;
        }

        private static decimal Redondear(decimal valor) =>
            Math.Round(valor, 2, MidpointRounding.AwayFromZero);
    }
}
