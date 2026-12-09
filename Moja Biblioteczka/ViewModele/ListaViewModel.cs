using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Moja_Biblioteczka.Modele;
using Moja_Biblioteczka.Serwisy;
using Moja_Biblioteczka.Widoki;
using System.Collections.ObjectModel;
namespace Moja_Biblioteczka.ViewModele;

/// <summary>Logika ekranu z listą książek.</summary>
public partial class ListaViewModel : ObservableObject
{
    private readonly MagazynKsiazek _magazyn;

    public ListaViewModel(MagazynKsiazek magazyn)
    {
        _magazyn = magazyn;
    }

    public ObservableCollection<Ksiazka> Ksiazki { get; } = new();

    [ObservableProperty]
    private bool _pusta;

    [ObservableProperty]
    private Ksiazka? _wybrana;

    /// <summary>Po kliknięciu książki otwiera formularz z jej Id.</summary>
    partial void OnWybranaChanged(Ksiazka? value)
    {
        if (value == null)
            return;
        string id = value.Id;
        Wybrana = null;
        Shell.Current.GoToAsync($"{nameof(FormularzStrona)}?Id={id}");
    }

    /// <summary>Wczytuje listę z pliku.</summary>
    [RelayCommand]
    private void Odswiez()
    {
        Ksiazki.Clear();
        foreach (var k in _magazyn.Wczytaj())
            Ksiazki.Add(k);
        Pusta = Ksiazki.Count == 0;
    }

    /// <summary>Otwiera pusty formularz.</summary>
    [RelayCommand]
    private Task Dodaj()
    {
        return Shell.Current.GoToAsync(nameof(FormularzStrona));
    }
}