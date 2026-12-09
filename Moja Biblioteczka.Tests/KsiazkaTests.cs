using Moja_Biblioteczka.Modele;

namespace Moja_Biblioteczka.Tests;

public class KsiazkaTests
{
    [Fact]
    public void NowaKsiazka_MaDomyslneWartosci()
    {
        var k = new Ksiazka();

        Assert.Equal("", k.Tytul);
        Assert.Equal("", k.Autor);
        Assert.Equal("", k.Notatka);
        Assert.Equal(0, k.Ocena);
        Assert.Equal(Ksiazka.DoPrzeczytania, k.Status);
    }

    [Fact]
    public void NowaKsiazka_MaUnikalneNiepusteId()
    {
        var a = new Ksiazka();
        var b = new Ksiazka();

        Assert.False(string.IsNullOrWhiteSpace(a.Id));
        Assert.NotEqual(a.Id, b.Id);
    }

    [Fact]
    public void Statusy_ZawierajaTrzyStatusyWKolejnosci()
    {
        Assert.Equal(new[] { "Do przeczytania", "Czytam", "Przeczytana" }, Ksiazka.Statusy);
    }
}
