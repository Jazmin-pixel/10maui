namespace Ejercicio10Jazmin;

public partial class MenuPage : ContentPage
{
	public MenuPage()
	{
        InitializeComponent();
    }

    private async void OnIrADetallesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new DetallePage());
    }
}