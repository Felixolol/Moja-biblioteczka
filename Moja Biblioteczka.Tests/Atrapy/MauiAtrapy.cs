using System.Diagnostics.CodeAnalysis;

// Zbieranie testów w jednym wątku: Shell.Current i Preferences.Default są statyczne,
// więc równoległe testy ViewModeli nadpisywałyby sobie stan.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

// Atrapy typów MAUI, których używają ViewModele. Mają te same nazwy, przestrzenie nazw
// i sygnatury co oryginały, więc kod aplikacji kompiluje się tu bez zmian.

namespace Microsoft.Maui.Controls
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public sealed class QueryPropertyAttribute : Attribute
    {
        public QueryPropertyAttribute(string name, string queryId)
        {
            Name = name;
            QueryId = queryId;
        }

        public string Name { get; }
        public string QueryId { get; }
    }

    /// <summary>Atrapa Shell: zapamiętuje trasy, do których "nawigowano".</summary>
    public class Shell
    {
        public static Shell Current { get; set; } = new Shell();

        public List<string> Trasy { get; } = new();

        public virtual Task GoToAsync(string trasa)
        {
            Trasy.Add(trasa);
            return Task.CompletedTask;
        }
    }
}

namespace Microsoft.Maui.Storage
{
    public interface IPreferences
    {
        T Get<T>(string key, T defaultValue);
        void Set<T>(string key, T value);
    }

    /// <summary>Atrapa Preferences trzymająca wartości w pamięci.</summary>
    public class PamiecPreferences : IPreferences
    {
        private readonly Dictionary<string, object?> _wartosci = new();

        public T Get<T>(string key, T defaultValue)
            => _wartosci.TryGetValue(key, out var v) && v is T t ? t : defaultValue;

        public void Set<T>(string key, T value) => _wartosci[key] = value;
    }

    public static class Preferences
    {
        public static IPreferences Default { get; set; } = new PamiecPreferences();
    }
}

namespace Moja_Biblioteczka.Widoki
{
    // ListaViewModel używa tylko nameof(FormularzStrona) do zbudowania trasy.
    public class FormularzStrona { }
}
