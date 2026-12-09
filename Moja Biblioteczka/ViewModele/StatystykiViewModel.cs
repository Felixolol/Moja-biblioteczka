using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Moja_Biblioteczka.Modele;
using Moja_Biblioteczka.Serwisy;
namespace Moja_Biblioteczka.ViewModele;

/// <summary>Ekran ze statystykami i imieniem użytkownika (Preferences).</summary>
public partial class StatystykiViewModel : ObservableObject
{
    private readonly MagazynKsiazek _magazyn;

    public StatystykiViewModel(MagazynKsiazek magazyn)
    {
        _magazyn = magazyn;
        Imie = Preferences.Default.Get("imie", "");
    }

    [ObservableProperty] private string _imie = "";
    [ObservableProperty] private int _przeczytane;
    [ObservableProperty] private int _czytam;
    [ObservableProperty] private int _doPrzeczytania;
    [ObservableProperty] private double _srednia;

    /// <summary>Zapamiętuje imię po każdej zmianie.</summary>
    partial void OnImieChanged(string value)
    {
        Preferences.Default.Set("imie", value);
    }

    /// <summary>Przelicza statystyki.</summary>
    [RelayCommand]
    private void Odswiez()
    {
        var lista = _magazyn.Wczytaj();
        Przeczytane = Statystyki.Policz(lista, Ksiazka.Przeczytana);
        Czytam = Statystyki.Policz(lista, Ksiazka.Czytam);
        DoPrzeczytania = Statystyki.Policz(lista, Ksiazka.DoPrzeczytania);
        Srednia = Statystyki.SredniaOcena(lista);
    }
}