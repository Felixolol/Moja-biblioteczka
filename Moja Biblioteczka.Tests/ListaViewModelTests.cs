using Moja_Biblioteczka.Modele;
using Moja_Biblioteczka.Serwisy;
using Moja_Biblioteczka.Tests.Pomocnicze;
using Moja_Biblioteczka.ViewModele;

namespace Moja_Biblioteczka.Tests;

public class ListaViewModelTests : IDisposable
{
    private readonly TymczasowyFolder _folder = new();
    private readonly MagazynKsiazek _magazyn;
    private readonly ListaViewModel _vm;

    public ListaViewModelTests()
    {
        Shell.Current = new Shell();
        _magazyn = new MagazynKsiazek(_folder.Sciezka);
        _vm = new ListaViewModel(_magazyn);
    }

    public void Dispose() => _folder.Dispose();

    [Fact]
    public void Odswiez_BrakKsiazek_UstawiaPusta()
    {
        _vm.OdswiezCommand.Execute(null);

        Assert.Empty(_vm.Ksiazki);
        Assert.True(_vm.Pusta);
    }

    [Fact]
    public void Odswiez_SaKsiazki_WypelniaListeIZerujePusta()
    {
        _magazyn.Zapisz(Dane.Ksiazka("A"));
        _magazyn.Zapisz(Dane.Ksiazka("B"));

        _vm.OdswiezCommand.Execute(null);

        Assert.Equal(new[] { "A", "B" }, _vm.Ksiazki.Select(k => k.Tytul));
        Assert.False(_vm.Pusta);
    }

    [Fact]
    public void Odswiez_WywolaneDwaRazy_NieDuplikujeWpisow()
    {
        _magazyn.Zapisz(Dane.Ksiazka("A"));

        _vm.OdswiezCommand.Execute(null);
        _vm.OdswiezCommand.Execute(null);

        Assert.Single(_vm.Ksiazki);
    }

    [Fact]
    public void Odswiez_PoUsunieciuOstatniejKsiazki_ZnowuUstawiaPusta()
    {
        var k = Dane.Ksiazka("A");
        _magazyn.Zapisz(k);
        _vm.OdswiezCommand.Execute(null);
        Assert.False(_vm.Pusta);

        _magazyn.Usun(k.Id);
        _vm.OdswiezCommand.Execute(null);

        Assert.True(_vm.Pusta);
        Assert.Empty(_vm.Ksiazki);
    }

    [Fact]
    public void Wybrana_UstawionaKsiazka_NawigujeDoFormularzaZJejId()
    {
        var k = Dane.Ksiazka("A");

        _vm.Wybrana = k;

        Assert.Equal(new[] { $"FormularzStrona?Id={k.Id}" }, Shell.Current.Trasy);
    }

    [Fact]
    public void Wybrana_PoNawigacji_ZostajeWyzerowanaZebyMoznaWybracTeSamaPonownie()
    {
        var k = Dane.Ksiazka("A");

        _vm.Wybrana = k;
        Assert.Null(_vm.Wybrana);

        _vm.Wybrana = k;
        Assert.Equal(2, Shell.Current.Trasy.Count);
    }

    [Fact]
    public void Wybrana_Null_NieNawiguje()
    {
        _vm.Wybrana = null;

        Assert.Empty(Shell.Current.Trasy);
    }

    [Fact]
    public async Task Dodaj_NawigujeDoPustegoFormularzaBezId()
    {
        await _vm.DodajCommand.ExecuteAsync(null);

        Assert.Equal(new[] { "FormularzStrona" }, Shell.Current.Trasy);
    }
}
