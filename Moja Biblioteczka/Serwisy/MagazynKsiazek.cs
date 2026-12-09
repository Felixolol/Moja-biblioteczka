using Moja_Biblioteczka.Modele;
using System.Text.Json;
namespace Moja_Biblioteczka.Serwisy;

/// <summary>Zapisuje i wczytuje książki z pliku JSON.</summary>
public class MagazynKsiazek
{
    private readonly string _plik;

    /// <summary>Tworzy magazyn zapisujący plik w podanym folderze.</summary>
    public MagazynKsiazek(string folder)
    {
        _plik = Path.Combine(folder, "ksiazki.json");
    }

    /// <summary>Wczytuje wszystkie książki.</summary>
    public List<Ksiazka> Wczytaj()
    {
        if (!File.Exists(_plik))
            return new List<Ksiazka>();
        string json = File.ReadAllText(_plik);
        return JsonSerializer.Deserialize<List<Ksiazka>>(json) ?? new List<Ksiazka>();
    }

    /// <summary>Dodaje nową książkę albo zmienia istniejącą (po Id).</summary>
    public void Zapisz(Ksiazka ksiazka)
    {
        var lista = Wczytaj();
        int numer = lista.FindIndex(k => k.Id == ksiazka.Id);
        if (numer >= 0)
            lista[numer] = ksiazka;
        else
            lista.Add(ksiazka);
        File.WriteAllText(_plik, JsonSerializer.Serialize(lista));
    }

    /// <summary>Usuwa książkę o podanym Id.</summary>
    public void Usun(string id)
    {
        var lista = Wczytaj();
        lista.RemoveAll(k => k.Id == id);
        File.WriteAllText(_plik, JsonSerializer.Serialize(lista));
    }
}