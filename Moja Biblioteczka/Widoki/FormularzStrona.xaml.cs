using Moja_Biblioteczka.ViewModele;
namespace Moja_Biblioteczka.Widoki;

public partial class FormularzStrona : ContentPage
{
    public FormularzStrona(FormularzViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}