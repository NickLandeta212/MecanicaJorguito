using SQLite;

namespace Taller___Semana_13
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;

        // Abre la base y crea las tablas la primera vez; después devuelve la misma conexión.
        public async Task<SQLiteAsyncConnection> InitializeAsync()
        {
            if (_database is not null)
                return _database;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "mecanica.db");
            var database = new SQLiteAsyncConnection(dbPath);

            await database.CreateTableAsync<Producto>();
            await database.CreateTableAsync<Factura>();
            await database.CreateTableAsync<DetalleFactura>();

            await SeedDataAsync(database);

            _database = database;
            return database;
        }

        private static async Task SeedDataAsync(SQLiteAsyncConnection database)
        {
            var count = await database.Table<Producto>().CountAsync();
            if (count == 0)
            {
                var productos = new List<Producto>
                {
                    new Producto { Nombre = "Juego de Bujías", Precio = 4.50m, Descripcion = "Repuesto para motor", Stock = 100 },
                    new Producto { Nombre = "Cambio de Aceite", Precio = 25.00m, Descripcion = "Incluye filtro", Stock = 80 },
                    new Producto { Nombre = "Alineación y Balanceo", Precio = 18.00m, Descripcion = "Servicio para cuatro ruedas", Stock = 50 },
                    new Producto { Nombre = "Pastillas de Freno", Precio = 32.00m, Descripcion = "Juego delantero", Stock = 60 },
                    new Producto { Nombre = "Batería", Precio = 85.00m, Descripcion = "12 V, libre de mantenimiento", Stock = 20 },
                    // Actividad 2: dos productos nuevos
                    new Producto { Nombre = "Filtro de Aire", Precio = 12.00m, Descripcion = "Repuesto para admisión", Stock = 70 },
                    new Producto { Nombre = "Amortiguador", Precio = 45.00m, Descripcion = "Unidad delantera", Stock = 30 }
                };
                await database.InsertAllAsync(productos);
            }
        }

        public async Task<List<Producto>> GetProductosAsync()
        {
            var database = await InitializeAsync();
            return await database.Table<Producto>().ToListAsync();
        }

        public async Task<int> SaveFacturaAsync(Factura factura, List<Producto> productos)
        {
            var database = await InitializeAsync();
            await database.InsertAsync(factura);

            var facturaId = factura.Id;

            foreach (var producto in productos.Where(m => m.Cantidad > 0))
            {
                var detalle = new DetalleFactura
                {
                    FacturaId = facturaId,
                    ProductoId = producto.Id,
                    NombreProducto = producto.Nombre,
                    Precio = producto.Precio,
                    Cantidad = producto.Cantidad,
                    Subtotal = producto.Subtotal
                };
                await database.InsertAsync(detalle);
            }
            return facturaId;
        }

        public async Task<List<DetalleFactura>> GetDetalleFacturaAsync(int facturaId)
        {
            var database = await InitializeAsync();
            return await database.Table<DetalleFactura>()
                .Where(d => d.FacturaId == facturaId)
                .ToListAsync();
        }
    }
}
