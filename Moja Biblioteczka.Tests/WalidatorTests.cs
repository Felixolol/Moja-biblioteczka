using Moja_Biblioteczka.Serwisy;

namespace Moja_Biblioteczka.Tests;

public class WalidatorTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SprawdzTytul_PustyTekst_ZwracaBlad(string? tekst)
    {
        Assert.Equal("Tytuł jest wymagany", Walidator.SprawdzTytul(tekst));
    }

    [Theory]
    [InlineData("Wiedźmin")]
    [InlineData("a")]
    [InlineData("  Pan Tadeusz  ")]
    public void SprawdzTytul_PoprawnyTekst_ZwracaPustyTekst(string tekst)
    {
        Assert.Equal("", Walidator.SprawdzTytul(tekst));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("\t ")]
    public void SprawdzAutora_PustyTekst_ZwracaBlad(string? tekst)
    {
        Assert.Equal("Autor jest wymagany", Walidator.SprawdzAutora(tekst));
    }

    [Fact]
    public void SprawdzAutora_PoprawnyTekst_ZwracaPustyTekst()
    {
        Assert.Equal("", Walidator.SprawdzAutora("Sapkowski"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SprawdzOcene_PustePole_JestDozwolone(string? tekst)
    {
        Assert.Equal("", Walidator.SprawdzOcene(tekst));
    }

    [Theory]
    [InlineData("1")]
    [InlineData("3")]
    [InlineData("5")]
    public void SprawdzOcene_LiczbaZZakresu_ZwracaPustyTekst(string tekst)
    {
        Assert.Equal("", Walidator.SprawdzOcene(tekst));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("6")]
    [InlineData("-1")]
    [InlineData("100")]
    [InlineData("abc")]
    [InlineData("3.5")]
    [InlineData("4x")]
    public void SprawdzOcene_NiepoprawnaWartosc_ZwracaBlad(string tekst)
    {
        Assert.Equal("Ocena musi być liczbą od 1 do 5", Walidator.SprawdzOcene(tekst));
    }
}
