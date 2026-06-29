using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio06Jazmin
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new PaginaDosFlyout();
        }

    }
}