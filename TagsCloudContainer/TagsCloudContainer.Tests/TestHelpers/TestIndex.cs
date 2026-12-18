using Autofac.Features.Indexed;

namespace TagsCloudContainer.Tests.TestHelpers;

internal static class TestIndex
{
    public static IIndex<string, T> From<T>(params (string Key, T Value)[] entries)
    {
        var dictionary = new Dictionary<string, T>(StringComparer.Ordinal);
        foreach (var (key, value) in entries)
        {
            dictionary[key] = value;
        }

        return new DictionaryIndex<T>(dictionary);
    }

    private sealed class DictionaryIndex<T>(Dictionary<string, T> items) : IIndex<string, T>
    {
        public T this[string key] => items[key];

        public bool TryGetValue(string key, out T value) => items.TryGetValue(key, out value!);
    }
}
