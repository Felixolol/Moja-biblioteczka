namespace Moja_Biblioteczka.Modele;

/// <summary>Jedna książka w biblioteczce.</summary>
public class Ksiazka
{
    public const string DoPrzeczytania = "Do przeczytania";
    public const string Czytam = "Czytam";
    public const string Przeczytana = "Przeczytana";

    /// <summary>Lista statusów do wyboru w formularzu.</summary>
    public static readonly string[] Statusy = { DoPrzeczytania, Czytam, Przeczytana };

    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Tytul { get; set; } = "";
    public string Autor { get; set; } = "";
    public string Status { get; set; } = DoPrzeczytania;
    public int Ocena { get; set; }
    public string Notatka { get; set; } = "";
}