using SQLite;
using System.ComponentModel;
using TableAttribute = SQLite.TableAttribute;

namespace Taller___Semana_13
{
    [Table("Productos")]
    public class Producto : INotifyPropertyChanged
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int Stock { get; set; }

        private int _cantidad = 0;

        // Solo pertenece a la compra en curso, por eso no se guarda en la tabla.
        [Ignore]
        public int Cantidad
        {
            get => _cantidad;
            set
            {
                _cantidad = value;
                OnPropertyChanged(nameof(Cantidad));
                OnPropertyChanged(nameof(Subtotal));
            }
        }

        [Ignore]
        public decimal Subtotal => Precio * Cantidad;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
