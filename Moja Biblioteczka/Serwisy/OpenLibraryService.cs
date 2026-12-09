using System.Text.Json;
namespace Moja_Biblioteczka.Serwisy;

/// <summary>Pobiera dane książki z Open Library po numerze ISBN.</summary>
public class OpenLibraryService
{
    private readonly HttpClient _http;
    public OpenLibraryService(HttpClient http) => _http = http;

    /// <summary>Zwraca tytuł i autora lub null, gdy nie znaleziono.</summary>
    public async Task<(string Tytul, string Autor)?> PobierzAsync(string isbn)
    {
        var url = $"https://openlibrary.org/api/books?bibkeys=ISBN:{isbn}&format=json&jscmd=data";
        return Parsuj(await _http.GetStringAsync(url), isbn);
    }

    /// <summary>Wyciąga tytuł i autora z odpowiedzi JSON.</summary>
    public static (string Tytul, string Autor)? Parsuj(string json, string isbn)
    {
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("ISBN:" + isbn, out var el)) return null;
        var tytul = el.GetProperty("title").GetString() ?? "";
        var autor = el.TryGetProperty("authors", out var a) && a.GetArrayLength() > 0
            ? a[0].GetProperty("name").GetString() ?? "" : "";
        return (tytul, autor);
    }
}