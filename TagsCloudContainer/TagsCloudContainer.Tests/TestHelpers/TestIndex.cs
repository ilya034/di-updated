using Autofac.Features.Indexed;

namespace TagsCloudContainer.Tests.TestHelpers;

internal static class TestIndex
{
    public static IIndex<string, T> From<T>(params (string Key, T Value)[] entries) =>
        From<string, T>(StringComparer.Ordinal, entries);

    public static IIndex<TKey, TValue> From<TKey, TValue>(params (TKey Key, TValue Value)[] entries)
        where TKey : notnull =>
        From(EqualityComparer<TKey>.Default, entries);

    private static IIndex<TKey, TValue> From<TKey, TValue>(
        IEqualityComparer<TKey> comparer,
        params (TKey Key, TValue Value)[] entries)
        where TKey : notnull
    {
        var dictionary = new Dictionary<TKey, TValue>(comparer);
        foreach (var (key, value) in entries)
        {
            dictionary[key] = value;
        }

        return new DictionaryIndex<TKey, TValue>(dictionary);
    }

    private sealed class DictionaryIndex<TKey, TValue>(Dictionary<TKey, TValue> items) : IIndex<TKey, TValue>
        where TKey : notnull
    {
        public TValue this[TKey key] => items[key];

        public bool TryGetValue(TKey key, out TValue value) => items.TryGetValue(key, out value!);
    }
}
