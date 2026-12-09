using Moja_Biblioteczka.ViewModele;
namespace Moja_Biblioteczka.Widoki;

public partial class StatystykiStrona : ContentPage
{
    private readonly StatystykiViewModel _vm;

    public StatystykiStrona(StatystykiViewModel vm)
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