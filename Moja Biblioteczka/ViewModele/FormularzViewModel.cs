using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Moja_Biblioteczka.Modele;
using Moja_Biblioteczka.Serwisy;
namespace Moja_Biblioteczka.ViewModele;

/// <summary>Formularz dodawania i edycji książki. Parametr Id jest pusty przy dodawaniu.</summary>
[QueryProperty(nameof(Id), "Id")]
public partial class FormularzViewModel : ObservableObject
{
    private readonly MagazynKsiazek _magazyn;
    private Ksiazka _ksiazka = new();

    public FormularzViewModel(MagazynKsiazek magazyn)
    {
        _magazyn = magazyn;
    }

    public string[] Statusy => Ksiazka.Statusy;

    [ObservableProperty] private string _id = "";
    [ObservableProperty] private string _tytul = "";
    [ObservableProperty] private string _autor = "";
    [ObservableProperty] private int _statusIndeks;
    [ObservableProperty] private string _ocenaTekst = "";
    [ObservableProperty] private string _notatka = "";
    [ObservableProperty] private string _bladTytulu = "";
    [ObservableProperty] private string _bladAutora = "";
    [ObservableProperty] private string _bladOceny = "";
    [ObservableProperty] private bool _czyEdycja;

    /// <summary>Gdy dostaniemy Id, wczytujemy książkę do edycji.</summary>
    partial void OnIdChanged(string value)
    {
        var k = _magazyn.Wczytaj().FirstOrDefault(x => x.Id == value);
        if (k == null)
            return;
        _ksiazka = k;
        Tytul = k.Tytul;
        Autor = k.Autor;
        StatusIndeks = Array.IndexOf(Ksiazka.Statusy, k.Status);
        OcenaTekst = k.Ocena == 0 ? "" : k.Ocena.ToString();
        Notatka = k.Notatka;
        CzyEdycja = true;
    }

    /// <summary>Sprawdza pola i zapisuje książkę.</summary>
    [RelayCommand]
    private async Task Zapisz()
    {
        BladTytulu = Walidator.SprawdzTytul(Tytul);
        BladAutora = Walidator.SprawdzAutora(Autor);
        BladOceny = Walidator.SprawdzOcene(OcenaTekst);
        if (BladTytulu != "" || BladAutora != "" || BladOceny != "")
            return;

        _ksiazka.Tytul = Tytul;
        _ksiazka.Autor = Autor;
        _ksiazka.Status = Ksiazka.Statusy[StatusIndeks];
        _ksiazka.Ocena = int.TryParse(OcenaTekst, out int ocena) ? ocena : 0;
        _ksiazka.Notatka = Notatka;
        _magazyn.Zapisz(_ksiazka);
        await Shell.Current.GoToAsync("..");
    }

    /// <summary>Usuwa edytowaną książkę.</summary>
    [RelayCommand]
    private async Task Usun()
    {
        _magazyn.Usun(_ksiazka.Id);
        await Shell.Current.GoToAsync("..");
    }
}