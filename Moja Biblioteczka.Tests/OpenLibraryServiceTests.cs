using System.Net;
using Moja_Biblioteczka.Serwisy;

namespace Moja_Biblioteczka.Tests;

public class OpenLibraryServiceTests
{
    private const string Isbn = "9780140328721";

    private const string OdpowiedzPelna = """
        {
          "ISBN:9780140328721": {
            "title": "Fantastic Mr Fox",
            "authors": [ { "name": "Roald Dahl", "url": "x" }, { "name": "Drugi Autor" } ]
          }
        }
        """;

    [Fact]
    public void Parsuj_PelnaOdpowiedz_ZwracaTytulIPierwszegoAutora()
    {
        var wynik = OpenLibraryService.Parsuj(OdpowiedzPelna, Isbn);

        Assert.NotNull(wynik);
        Assert.Equal("Fantastic Mr Fox", wynik!.Value.Tytul);
        Assert.Equal("Roald Dahl", wynik.Value.Autor);
    }

    [Fact]
    public void Parsuj_PustyObiekt_ZwracaNull()
    {
        Assert.Null(OpenLibraryService.Parsuj("{}", Isbn));
    }

    [Fact]
    public void Parsuj_OdpowiedzDlaInnegoIsbn_ZwracaNull()
    {
        Assert.Null(OpenLibraryService.Parsuj(OdpowiedzPelna, "0000000000"));
    }

    [Fact]
    public void Parsuj_BrakAutorow_ZwracaPustegoAutora()
    {
        const string json = """{ "ISBN:123": { "title": "Bez autora" } }""";

        var wynik = OpenLibraryService.Parsuj(json, "123");

        Assert.Equal(("Bez autora", ""), wynik);
    }

    [Fact]
    public void Parsuj_PustaTablicaAutorow_ZwracaPustegoAutora()
    {
        const string json = """{ "ISBN:123": { "title": "Anonim", "authors": [] } }""";

        var wynik = OpenLibraryService.Parsuj(json, "123");

        Assert.Equal(("Anonim", ""), wynik);
    }

    [Fact]
    public void Parsuj_NiepoprawnyJson_RzucaJsonException()
    {
        Assert.ThrowsAny<System.Text.Json.JsonException>(() => OpenLibraryService.Parsuj("to nie json", Isbn));
    }

    [Fact]
    public async Task PobierzAsync_WolaOpenLibraryZIsbnWUrlIParsujeOdpowiedz()
    {
        var handler = new AtrapaHandlera(OdpowiedzPelna);
        var serwis = new OpenLibraryService(new HttpClient(handler));

        var wynik = await serwis.PobierzAsync(Isbn);

        Assert.Equal(("Fantastic Mr Fox", "Roald Dahl"), wynik);
        Assert.NotNull(handler.Zapytanie);
        Assert.Equal("openlibrary.org", handler.Zapytanie!.RequestUri!.Host);
        Assert.Contains($"ISBN:{Isbn}", handler.Zapytanie.RequestUri.Query);
    }

    [Fact]
    public async Task PobierzAsync_NieznanyIsbn_ZwracaNull()
    {
        var serwis = new OpenLibraryService(new HttpClient(new AtrapaHandlera("{}")));

        Assert.Null(await serwis.PobierzAsync("000"));
    }

    [Fact]
    public async Task PobierzAsync_BladSerwera_RzucaHttpRequestException()
    {
        var handler = new AtrapaHandlera("", HttpStatusCode.InternalServerError);
        var serwis = new OpenLibraryService(new HttpClient(handler));

        await Assert.ThrowsAsync<HttpRequestException>(() => serwis.PobierzAsync(Isbn));
    }

    private sealed class AtrapaHandlera : HttpMessageHandler
    {
        private readonly string _tresc;
        private readonly HttpStatusCode _kod;

        public AtrapaHandlera(string tresc, HttpStatusCode kod = HttpStatusCode.OK)
        {
            _tresc = tresc;
            _kod = kod;
        }

        public HttpRequestMessage? Zapytanie { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Zapytanie = request;
            return Task.FromResult(new HttpResponseMessage(_kod) { Content = new StringContent(_tresc) });
        }
    }
}
