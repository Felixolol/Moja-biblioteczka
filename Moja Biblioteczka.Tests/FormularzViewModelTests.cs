using Moja_Biblioteczka.Modele;
using Moja_Biblioteczka.Serwisy;
using Moja_Biblioteczka.Tests.Pomocnicze;
using Moja_Biblioteczka.ViewModele;

namespace Moja_Biblioteczka.Tests;

public class FormularzViewModelTests : IDisposable
{
    private readonly TymczasowyFolder _folder = new();
    private readonly MagazynKsiazek _magazyn;
    private readonly FormularzViewModel _vm;

    public FormularzViewModelTests()
    {
        Shell.Current = new Shell();
        _magazyn = new MagazynKsiazek(_folder.Sciezka);
        _vm = new FormularzViewModel(_magazyn);
    }

    public void Dispose() => _folder.Dispose();

    [Fact]
    public void NowyFormularz_JestPustyINieJestWTrybieEdycji()
    {
        Assert.Equal("", _vm.Tytul);
        Assert.Equal("", _vm.Autor);
        Assert.Equal("", _vm.OcenaTekst);
        Assert.Equal(0, _vm.StatusIndeks);
        Assert.False(_vm.CzyEdycja);
        Assert.Equal(Ksiazka.Statusy, _vm.Statusy);
    }

    [Fact]
    public async Task Zapisz_PustyTytul_UstawiaBladINieZapisujeKsiazki()
    {
        _vm.Autor = "Prus";

        await _vm.ZapiszCommand.ExecuteAsync(null);

        Assert.Equal("Tytuł jest wymagany", _vm.BladTytulu);
        Assert.Equal("", _vm.BladAutora);
        Assert.Empty(_magazyn.Wczytaj());
        Assert.Empty(Shell.Current.Trasy);
    }

    [Fact]
    public async Task Zapisz_PustyAutor_UstawiaBladAutora()
    {
        _vm.Tytul = "Lalka";

        await _vm.ZapiszCommand.ExecuteAsync(null);

        Assert.Equal("Autor jest wymagany", _vm.BladAutora);
        Assert.Equal("", _vm.BladTytulu);
        Assert.Empty(_magazyn.Wczytaj());
    }

    [Theory]
    [InlineData("0")]
    [InlineData("6")]
    [InlineData("abc")]
    public async Task Zapisz_NiepoprawnaOcena_UstawiaBladOcenyINieZapisuje(string ocena)
    {
        _vm.Tytul = "Lalka";
        _vm.Autor = "Prus";
        _vm.OcenaTekst = ocena;

        await _vm.ZapiszCommand.ExecuteAsync(null);

        Assert.Equal("Ocena musi być liczbą od 1 do 5", _vm.BladOceny);
        Assert.Empty(_magazyn.Wczytaj());
        Assert.Empty(Shell.Current.Trasy);
    }

    [Fact]
    public async Task Zapisz_WszystkiePolaPuste_UstawiaWszystkieBledyTytuluIAutora()
    {
        await _vm.ZapiszCommand.ExecuteAsync(null);

        Assert.NotEqual("", _vm.BladTytulu);
        Assert.NotEqual("", _vm.BladAutora);
        Assert.Equal("", _vm.BladOceny); // ocena jest opcjonalna
    }

    [Fact]
    public async Task Zapisz_PoprawneDane_ZapisujeKsiazkeIWracaDoListy()
    {
        _vm.Tytul = "Lalka";
        _vm.Autor = "Prus";
        _vm.StatusIndeks = 2;
        _vm.OcenaTekst = "5";
        _vm.Notatka = "Klasyka";

        await _vm.ZapiszCommand.ExecuteAsync(null);

        var k = Assert.Single(_magazyn.Wczytaj());
        Assert.Equal("Lalka", k.Tytul);
        Assert.Equal("Prus", k.Autor);
        Assert.Equal(Ksiazka.Przeczytana, k.Status);
        Assert.Equal(5, k.Ocena);
        Assert.Equal("Klasyka", k.Notatka);
        Assert.Equal(new[] { ".." }, Shell.Current.Trasy);
    }

    [Fact]
    public async Task Zapisz_PustaOcena_ZapisujeOceneZero()
    {
        _vm.Tytul = "Lalka";
        _vm.Autor = "Prus";
        _vm.OcenaTekst = "";

        await _vm.ZapiszCommand.ExecuteAsync(null);

        Assert.Equal(0, Assert.Single(_magazyn.Wczytaj()).Ocena);
        Assert.Equal("", _vm.BladOceny);
    }

    [Theory]
    [InlineData(0, Ksiazka.DoPrzeczytania)]
    [InlineData(1, Ksiazka.Czytam)]
    [InlineData(2, Ksiazka.Przeczytana)]
    public async Task Zapisz_MapujeIndeksStatusuNaNazweStatusu(int indeks, string oczekiwany)
    {
        _vm.Tytul = "T";
        _vm.Autor = "A";
        _vm.StatusIndeks = indeks;

        await _vm.ZapiszCommand.ExecuteAsync(null);

        Assert.Equal(oczekiwany, Assert.Single(_magazyn.Wczytaj()).Status);
    }

    [Fact]
    public async Task Zapisz_PoPoprawieniuBledow_CzyscBledyIZapisuje()
    {
        await _vm.ZapiszCommand.ExecuteAsync(null);
        Assert.NotEqual("", _vm.BladTytulu);

        _vm.Tytul = "Lalka";
        _vm.Autor = "Prus";
        await _vm.ZapiszCommand.ExecuteAsync(null);

        Assert.Equal("", _vm.BladTytulu);
        Assert.Equal("", _vm.BladAutora);
        Assert.Single(_magazyn.Wczytaj());
    }

    [Fact]
    public void UstawienieId_IstniejacejKsiazki_WczytujeJejDaneDoFormularza()
    {
        var k = Dane.Ksiazka("Quo vadis", "Sienkiewicz", Ksiazka.Czytam, 4, "W połowie");
        _magazyn.Zapisz(k);

        _vm.Id = k.Id;

        Assert.True(_vm.CzyEdycja);
        Assert.Equal("Quo vadis", _vm.Tytul);
        Assert.Equal("Sienkiewicz", _vm.Autor);
        Assert.Equal(1, _vm.StatusIndeks);
        Assert.Equal("4", _vm.OcenaTekst);
        Assert.Equal("W połowie", _vm.Notatka);
    }

    [Fact]
    public void UstawienieId_KsiazkaBezOceny_PokazujePustaOcene()
    {
        var k = Dane.Ksiazka(ocena: 0);
        _magazyn.Zapisz(k);

        _vm.Id = k.Id;

        Assert.Equal("", _vm.OcenaTekst);
    }

    [Fact]
    public void UstawienieId_NieistniejacejKsiazki_NieWlaczaTrybuEdycji()
    {
        _vm.Id = "nie-ma-takiego";

        Assert.False(_vm.CzyEdycja);
        Assert.Equal("", _vm.Tytul);
    }

    [Fact]
    public async Task Zapisz_WTrybieEdycji_AktualizujeIstniejacaKsiazkeBezDuplikatu()
    {
        var k = Dane.Ksiazka("Stary", "Autor");
        _magazyn.Zapisz(k);
        _vm.Id = k.Id;

        _vm.Tytul = "Nowy";
        await _vm.ZapiszCommand.ExecuteAsync(null);

        var wynik = Assert.Single(_magazyn.Wczytaj());
        Assert.Equal(k.Id, wynik.Id);
        Assert.Equal("Nowy", wynik.Tytul);
    }

    [Fact]
    public async Task Usun_WTrybieEdycji_UsuwaKsiazkeIWracaDoListy()
    {
        var k = Dane.Ksiazka("Do usunięcia");
        var zostaje = Dane.Ksiazka("Zostaje");
        _magazyn.Zapisz(k);
        _magazyn.Zapisz(zostaje);
        _vm.Id = k.Id;

        await _vm.UsunCommand.ExecuteAsync(null);

        Assert.Equal(zostaje.Id, Assert.Single(_magazyn.Wczytaj()).Id);
        Assert.Equal(new[] { ".." }, Shell.Current.Trasy);
    }
}
