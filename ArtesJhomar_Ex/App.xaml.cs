using Microsoft.Extensions.DependencyInjection;

namespace ArtesJhomar_Ex
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new ListaVariedades()));
        }
    }
}