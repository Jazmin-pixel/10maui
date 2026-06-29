using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio10Jazmin
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new MenuPage());
        }

    }
}