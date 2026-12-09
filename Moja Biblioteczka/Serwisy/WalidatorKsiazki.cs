namespace Moja_Biblioteczka.Serwisy;

/// <summary>Sprawdza pola formularza. Pusty tekst oznacza, że wszystko jest dobrze.</summary>
public static class Walidator
{
    /// <summary>Sprawdza tytuł.</summary>
    public static string SprawdzTytul(string? tekst)
    {
        if (string.IsNullOrWhiteSpace(tekst))
            return "Tytuł jest wymagany";
        return "";
    }

    /// <summary>Sprawdza autora.</summary>
    public static string SprawdzAutora(string? tekst)
    {
        if (string.IsNullOrWhiteSpace(tekst))
            return "Autor jest wymagany";
        return "";
    }

    /// <summary>Ocena może być pusta albo liczbą od 1 do 5.</summary>
    public static string SprawdzOcene(string? tekst)
    {
        if (string.IsNullOrWhiteSpace(tekst))
            return "";
        if (!int.TryParse(tekst, out int ocena) || ocena < 1 || ocena > 5)
            return "Ocena musi być liczbą od 1 do 5";
        return "";
    }
}