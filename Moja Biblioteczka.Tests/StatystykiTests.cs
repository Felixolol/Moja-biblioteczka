using Moja_Biblioteczka.Modele;
using Moja_Biblioteczka.Serwisy;
using Moja_Biblioteczka.Tests.Pomocnicze;

namespace Moja_Biblioteczka.Tests;

public class StatystykiTests
{
    [Fact]
    public void Policz_PustaLista_ZwracaZero()
    {
        Assert.Equal(0, Statystyki.Policz(new List<Ksiazka>(), Ksiazka.Czytam));
    }

    [Fact]
    public void Policz_LiczyTylkoKsiazkiOPodanymStatusie()
    {
        var lista = new List<Ksiazka>
        {
            Dane.Ksiazka(status: Ksiazka.Przeczytana),
            Dane.Ksiazka(status: Ksiazka.Przeczytana),
            Dane.Ksiazka(status: Ksiazka.Czytam),
            Dane.Ksiazka(status: Ksiazka.DoPrzeczytania),
        };

        Assert.Equal(2, Statystyki.Policz(lista, Ksiazka.Przeczytana));
        Assert.Equal(1, Statystyki.Policz(lista, Ksiazka.Czytam));
        Assert.Equal(1, Statystyki.Policz(lista, Ksiazka.DoPrzeczytania));
    }

    [Fact]
    public void Policz_NieznanyStatus_ZwracaZero()
    {
        var lista = new List<Ksiazka> { Dane.Ksiazka(status: Ksiazka.Czytam) };

        Assert.Equal(0, Statystyki.Policz(lista, "Porzucona"));
    }

    [Fact]
    public void SredniaOcena_PustaLista_ZwracaZero()
    {
        Assert.Equal(0, Statystyki.SredniaOcena(new List<Ksiazka>()));
    }

    [Fact]
    public void SredniaOcena_WszystkieBezOceny_ZwracaZero()
    {
        var lista = new List<Ksiazka> { Dane.Ksiazka(ocena: 0), Dane.Ksiazka(ocena: 0) };

        Assert.Equal(0, Statystyki.SredniaOcena(lista));
    }

    [Fact]
    public void SredniaOcena_PomijaKsiazkiBezOceny()
    {
        var lista = new List<Ksiazka>
        {
            Dane.Ksiazka(ocena: 4),
            Dane.Ksiazka(ocena: 0),   // pominięta
            Dane.Ksiazka(ocena: 5),
        };

        Assert.Equal(4.5, Statystyki.SredniaOcena(lista), 3);
    }

    [Fact]
    public void SredniaOcena_JednaKsiazka_ZwracaJejOcene()
    {
        Assert.Equal(3, Statystyki.SredniaOcena(new List<Ksiazka> { Dane.Ksiazka(ocena: 3) }), 3);
    }
}
