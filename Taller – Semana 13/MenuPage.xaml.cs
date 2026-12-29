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

    private void OnDescuentoChanged(object? sender, CheckedChangedEventArgs e)
    {
        UpdateTotal();
    }

    private void UpdateTotal()
    {
        var subtotal = _productos.Sum(m => m.Subtotal);

        // Actividad 2: el descuento solo se puede marcar si el subtotal supera $50
        chkDescuento.IsEnabled = subtotal > Factura.LimiteDescuento;
        if (!chkDescuento.IsEnabled)
            chkDescuento.IsChecked = false;

        decimal descuento = 0;
        if (chkDescuento.IsChecked)
            descuento = Factura.CalcularDescuento(subtotal);

        lblDescuento.IsVisible = descuento > 0;
        lblDescuento.Text = $"Descuento aplicado (5%): -${descuento:F2}";
        lblTotal.Text = $"Total: ${subtotal - descuento:F2}";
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
            Fecha = DateTime.Now,
            Subtotal = productosSeleccionados.Sum(m => m.Subtotal),
        };

        if (chkDescuento.IsChecked)
            factura.Descuento = Factura.CalcularDescuento(factura.Subtotal);

        factura.Impuesto = Factura.CalcularIva(factura.Subtotal - factura.Descuento);
        factura.Total = factura.Subtotal - factura.Descuento + factura.Impuesto;

        var facturaId = await _databaseService.SaveFacturaAsync(factura, productosSeleccionados);
        factura.Id = facturaId;

        await Navigation.PushAsync(new FacturaPage(factura));
    }
}
