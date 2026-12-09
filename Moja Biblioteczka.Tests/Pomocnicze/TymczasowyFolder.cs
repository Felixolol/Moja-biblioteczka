namespace Moja_Biblioteczka.Tests.Pomocnicze;

/// <summary>Unikalny folder tymczasowy, usuwany po teście.</summary>
public sealed class TymczasowyFolder : IDisposable
{
    public string Sciezka { get; } =
        Path.Combine(Path.GetTempPath(), "biblioteczka_testy_" + Guid.NewGuid().ToString("N"));

    public TymczasowyFolder() => Directory.CreateDirectory(Sciezka);

    public void Dispose()
    {
        try { Directory.Delete(Sciezka, true); } catch { /* sprzątanie best-effort */ }
    }
}
