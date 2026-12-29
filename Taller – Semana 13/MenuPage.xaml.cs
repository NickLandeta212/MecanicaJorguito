using System.Collections.ObjectModel;

namespace Taller___Semana_13;

public partial class MenuPage : ContentPage
{
    private readonly ObservableCollection<Producto> _productos;
    private readonly DatabaseService _databaseService;

    public MenuPage()
    {
        InitializeComponent();
        _databaseService = new DatabaseService();
        _productos = new ObservableCollection<Producto>();
        ProductosCollectionView.ItemsSource = _productos;
        LoadProductos();
    }

    private async void LoadProductos()
    {
        var productos = await _databaseService.GetProductosAsync();
        _productos.Clear();
        foreach (var producto in productos)
        {
            producto.PropertyChanged += OnProductoPropertyChanged;
            _productos.Add(producto);
        }
        UpdateTotal();
    }

    private void OnProductoPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Producto.Subtotal))
            UpdateTotal();
    }

    private void OnIncrementClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Producto producto)
            producto.Cantidad++;
    }

    private void OnDecrementClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Producto producto)
            if (producto.Cantidad > 0)
                producto.Cantidad--;
    }

    private void OnDescuentoToggled(object? sender, ToggledEventArgs e) => UpdateTotal();

    // Total del catálogo: subtotal menos descuento, sin IVA.
    private void UpdateTotal()
    {
        var subtotal = _productos.Sum(m => m.Subtotal);

        swDescuento.IsEnabled = Factura.PermiteDescuento(subtotal);
        if (!swDescuento.IsEnabled)
            swDescuento.IsToggled = false;

        var factura = new Factura();
        factura.Calcular(subtotal, swDescuento.IsToggled);

        lblDescuento.IsVisible = factura.Descuento > 0;
        lblDescuento.Text = $"Descuento aplicado (5%): -${factura.Descuento:F2}";
        lblTotal.Text = $"Total: ${factura.Subtotal - factura.Descuento:F2}";
    }

    private async void OnGenerarFacturaClicked(object? sender, EventArgs e)
    {
        var productosSeleccionados = _productos.Where(m => m.Cantidad > 0).ToList();

        if (!productosSeleccionados.Any())
        {
            await DisplayAlertAsync("Error", "Seleccione al menos un producto", "OK");
            return;
        }

        var factura = new Factura
        {
            NumeroFactura = $"FAC-{DateTime.Now:yyyyMMddHHmmss}",
            Fecha = DateTime.Now
        };
        factura.Calcular(productosSeleccionados.Sum(m => m.Subtotal), swDescuento.IsToggled);

        var facturaId = await _databaseService.SaveFacturaAsync(factura, productosSeleccionados);
        factura.Id = facturaId;

        await Navigation.PushAsync(new FacturaPage(factura));
    }
}
