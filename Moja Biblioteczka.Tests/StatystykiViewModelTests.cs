using Moja_Biblioteczka.Modele;
using Moja_Biblioteczka.Serwisy;
using Moja_Biblioteczka.Tests.Pomocnicze;
using Moja_Biblioteczka.ViewModele;

namespace Moja_Biblioteczka.Tests;

public class StatystykiViewModelTests : IDisposable
{
    private readonly TymczasowyFolder _folder = new();
    private readonly MagazynKsiazek _magazyn;

    public StatystykiViewModelTests()
    {
        Preferences.Default = new PamiecPreferences();
        _magazyn = new MagazynKsiazek(_folder.Sciezka);
    }

    public void Dispose() => _folder.Dispose();

    [Fact]
    public void Konstruktor_BezZapisanegoImienia_UstawiaPusteImie()
    {
        var vm = new StatystykiViewModel(_magazyn);

        Assert.Equal("", vm.Imie);
    }

    [Fact]
    public void Konstruktor_WczytujeZapisaneImieZPreferencji()
    {
        Preferences.Default.Set("imie", "Ola");

        var vm = new StatystykiViewModel(_magazyn);

        Assert.Equal("Ola", vm.Imie);
    }

    [Fact]
    public void ZmianaImienia_ZapisujeJeWPreferencjach()
    {
        var vm = new StatystykiViewModel(_magazyn);

        vm.Imie = "Kasia";

        Assert.Equal("Kasia", Preferences.Default.Get("imie", ""));
    }

    [Fact]
    public void ImieZapisaneWJednymViewModelu_JestWidoczneWNastepnym()
    {
        new StatystykiViewModel(_magazyn).Imie = "Tomek";

        Assert.Equal("Tomek", new StatystykiViewModel(_magazyn).Imie);
    }

    [Fact]
    public void Odswiez_PustaBiblioteczka_UstawiaSameZera()
    {
        var vm = new StatystykiViewModel(_magazyn);

        vm.OdswiezCommand.Execute(null);

        Assert.Equal(0, vm.Przeczytane);
        Assert.Equal(0, vm.Czytam);
        Assert.Equal(0, vm.DoPrzeczytania);
        Assert.Equal(0, vm.Srednia);
    }

    [Fact]
    public void Odswiez_LiczyKsiazkiWedlugStatusuISrednia()
    {
        _magazyn.Zapisz(Dane.Ksiazka(status: Ksiazka.Przeczytana, ocena: 4));
        _magazyn.Zapisz(Dane.Ksiazka(status: Ksiazka.Przeczytana, ocena: 5));
        _magazyn.Zapisz(Dane.Ksiazka(status: Ksiazka.Czytam));
        _magazyn.Zapisz(Dane.Ksiazka(status: Ksiazka.DoPrzeczytania));
        _magazyn.Zapisz(Dane.Ksiazka(status: Ksiazka.DoPrzeczytania));
        _magazyn.Zapisz(Dane.Ksiazka(status: Ksiazka.DoPrzeczytania));
        var vm = new StatystykiViewModel(_magazyn);

        vm.OdswiezCommand.Execute(null);

        Assert.Equal(2, vm.Przeczytane);
        Assert.Equal(1, vm.Czytam);
        Assert.Equal(3, vm.DoPrzeczytania);
        Assert.Equal(4.5, vm.Srednia, 3);
    }

    [Fact]
    public void Odswiez_PoDodaniuKsiazki_PrzeliczaStatystykiPonownie()
    {
        var vm = new StatystykiViewModel(_magazyn);
        vm.OdswiezCommand.Execute(null);
        Assert.Equal(0, vm.Czytam);

        _magazyn.Zapisz(Dane.Ksiazka(status: Ksiazka.Czytam));
        vm.OdswiezCommand.Execute(null);

        Assert.Equal(1, vm.Czytam);
    }
}
