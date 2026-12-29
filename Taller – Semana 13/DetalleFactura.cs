using SQLite;
using TableAttribute = SQLite.TableAttribute;

namespace Taller___Semana_13
{
    [Table("DetalleFacturas")]
    public class DetalleFactura
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int FacturaId { get; set; }
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
    }
}
