namespace Taller___Semana_13
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnIngresarClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new MenuPage());
        }
    }
}
