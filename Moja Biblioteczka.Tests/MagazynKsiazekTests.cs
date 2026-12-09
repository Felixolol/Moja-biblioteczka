using Moja_Biblioteczka.Modele;
using Moja_Biblioteczka.Serwisy;
using Moja_Biblioteczka.Tests.Pomocnicze;

namespace Moja_Biblioteczka.Tests;

public class MagazynKsiazekTests : IDisposable
{
    private readonly TymczasowyFolder _folder = new();
    private readonly MagazynKsiazek _magazyn;

    public MagazynKsiazekTests() => _magazyn = new MagazynKsiazek(_folder.Sciezka);

    public void Dispose() => _folder.Dispose();

    [Fact]
    public void Wczytaj_BezPliku_ZwracaPustaListe()
    {
        Assert.Empty(_magazyn.Wczytaj());
    }

    [Fact]
    public void Zapisz_NowaKsiazka_JestPotemWczytana_ZeWszystkimiPolami()
    {
        var k = Dane.Ksiazka("Lalka", "Prus", Ksiazka.Przeczytana, 5, "Świetna");

        _magazyn.Zapisz(k);
        var wynik = Assert.Single(_magazyn.Wczytaj());

        Assert.Equal(k.Id, wynik.Id);
        Assert.Equal("Lalka", wynik.Tytul);
        Assert.Equal("Prus", wynik.Autor);
        Assert.Equal(Ksiazka.Przeczytana, wynik.Status);
        Assert.Equal(5, wynik.Ocena);
        Assert.Equal("Świetna", wynik.Notatka);
    }

    [Fact]
    public void Zapisz_KilkaKsiazek_ZachowujeKolejnoscDodania()
    {
        _magazyn.Zapisz(Dane.Ksiazka("A"));
        _magazyn.Zapisz(Dane.Ksiazka("B"));
        _magazyn.Zapisz(Dane.Ksiazka("C"));

        Assert.Equal(new[] { "A", "B", "C" }, _magazyn.Wczytaj().Select(k => k.Tytul));
    }

    [Fact]
    public void Zapisz_ZnaneId_NadpisujeZamiastDuplikowac()
    {
        var k = Dane.Ksiazka("Stary tytuł");
        _magazyn.Zapisz(k);

        k.Tytul = "Nowy tytuł";
        k.Ocena = 4;
        _magazyn.Zapisz(k);

        var wynik = Assert.Single(_magazyn.Wczytaj());
        Assert.Equal("Nowy tytuł", wynik.Tytul);
        Assert.Equal(4, wynik.Ocena);
    }

    [Fact]
    public void Zapisz_ObslugujePolskieZnaki()
    {
        _magazyn.Zapisz(Dane.Ksiazka("Zażółć gęślą jaźń", "Łukasz Żółkiewski"));

        var wynik = Assert.Single(_magazyn.Wczytaj());
        Assert.Equal("Zażółć gęślą jaźń", wynik.Tytul);
        Assert.Equal("Łukasz Żółkiewski", wynik.Autor);
    }

    [Fact]
    public void Usun_IstniejacaKsiazka_ZostawiaPozostale()
    {
        var a = Dane.Ksiazka("A");
        var b = Dane.Ksiazka("B");
        _magazyn.Zapisz(a);
        _magazyn.Zapisz(b);

        _magazyn.Usun(a.Id);

        var wynik = Assert.Single(_magazyn.Wczytaj());
        Assert.Equal(b.Id, wynik.Id);
    }

    [Fact]
    public void Usun_NieistniejaceId_NieZmieniaListy()
    {
        _magazyn.Zapisz(Dane.Ksiazka("A"));

        _magazyn.Usun("nie-ma-takiego-id");

        Assert.Single(_magazyn.Wczytaj());
    }

    [Fact]
    public void Usun_BezWczesniejszegoPliku_NieRzucaWyjatku()
    {
        var wyjatek = Record.Exception(() => _magazyn.Usun("cokolwiek"));

        Assert.Null(wyjatek);
        Assert.Empty(_magazyn.Wczytaj());
    }

    [Fact]
    public void NowaInstancjaMagazynu_WidziDaneZapisaneWczesniej()
    {
        var k = Dane.Ksiazka("Trwała");
        _magazyn.Zapisz(k);

        var innyMagazyn = new MagazynKsiazek(_folder.Sciezka);

        Assert.Equal(k.Id, Assert.Single(innyMagazyn.Wczytaj()).Id);
    }

    [Fact]
    public void RozneFoldery_DajaNiezalezneMagazyny()
    {
        using var drugi = new TymczasowyFolder();
        _magazyn.Zapisz(Dane.Ksiazka("Tylko tu"));

        Assert.Empty(new MagazynKsiazek(drugi.Sciezka).Wczytaj());
    }
}
