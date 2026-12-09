using Moja_Biblioteczka.Modele;
namespace Moja_Biblioteczka.Serwisy;

/// <summary>Proste obliczenia na liście książek.</summary>
public static class Statystyki
{
    /// <summary>Liczy książki o danym statusie.</summary>
    public static int Policz(List<Ksiazka> lista, string status)
    {
        return lista.Count(k => k.Status == status);
    }

    /// <summary>Średnia ocena (książki bez oceny są pomijane).</summary>
    public static double SredniaOcena(List<Ksiazka> lista)
    {
        var ocenione = lista.Where(k => k.Ocena > 0).ToList();
        if (ocenione.Count == 0)
            return 0;
        return ocenione.Average(k => k.Ocena);
    }
}