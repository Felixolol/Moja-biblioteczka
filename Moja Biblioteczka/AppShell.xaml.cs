using Moja_Biblioteczka.Widoki;
namespace Moja_Biblioteczka
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(FormularzStrona), typeof(FormularzStrona));
        }
    }
}
