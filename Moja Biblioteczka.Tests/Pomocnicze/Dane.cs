using Moja_Biblioteczka.Modele;

namespace Moja_Biblioteczka.Tests.Pomocnicze;

public static class Dane
{
    public static Ksiazka Ksiazka(string tytul = "Wiedźmin", string autor = "Sapkowski",
        string status = Modele.Ksiazka.DoPrzeczytania, int ocena = 0, string notatka = "")
        => new()
        {
            Tytul = tytul,
            Autor = autor,
            Status = status,
            Ocena = ocena,
            Notatka = notatka
        };
}
