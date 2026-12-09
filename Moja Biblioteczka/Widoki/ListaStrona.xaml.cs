using Moja_Biblioteczka.ViewModele;
namespace Moja_Biblioteczka.Widoki;

public partial class ListaStrona : ContentPage
{
    private readonly ListaViewModel _vm;

    public ListaStrona(ListaViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.OdswiezCommand.Execute(null);
    }
}