using Autofac.Features.Indexed;

namespace TagsCloudContainer.Core.Common;

public static class IndexExtensions
{
    public static T GetRequired<T>(this IIndex<string, T> index, string key, string entityDescription)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        return GetOrThrow(index, key.ToLowerInvariant(), entityDescription);
    }

    public static T GetRequired<T>(this IIndex<Type, T> index, Type key, string entityDescription)
    {
        ArgumentNullException.ThrowIfNull(key);
        if (!index.TryGetValue(key, out var item))
        {
            throw new NotSupportedException($"Unsupported {entityDescription}: '{key.Name}'.");
        }

        return item;
    }

    public static T GetByFileExtension<T>(this IIndex<string, T> index, string filePath, string entityDescription)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        return GetOrThrow(index, Path.GetExtension(filePath).ToLowerInvariant(), entityDescription);
    }

    private static T GetOrThrow<T>(IIndex<string, T> index, string normalizedKey, string entityDescription)
    {
        if (!index.TryGetValue(normalizedKey, out var item))
        {
            throw new NotSupportedException($"Unsupported {entityDescription}: '{normalizedKey}'.");
        }

        return item;
    }
}
