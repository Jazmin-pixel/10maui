namespace Ejercicio10Jazmin;

public partial class DetallePage : ContentPage
{
	public DetallePage()
	{
		InitializeComponent();
	}

    private async void OnVolverAtrasClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}