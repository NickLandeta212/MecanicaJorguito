using SQLite;
using TableAttribute = SQLite.TableAttribute;

namespace Taller___Semana_13
{
    [Table("Facturas")]
    public class Factura
    {
        public const decimal Iva = 0.15m;
        public const decimal PorcentajeDescuento = 0.05m;
        public const decimal LimiteDescuento = 50m; // el subtotal debe superar este valor

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string NumeroFactura { get; set; } = "";
        public DateTime Fecha { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Descuento { get; set; } // 0 = sin descuento
        public decimal Impuesto { get; set; }
        public decimal Total { get; set; }

        public static decimal CalcularIva(decimal subtotal) =>
            Math.Round(subtotal * Iva, 2, MidpointRounding.AwayFromZero);

        public static decimal CalcularDescuento(decimal subtotal) =>
            Math.Round(subtotal * PorcentajeDescuento, 2, MidpointRounding.AwayFromZero);
    }
}
