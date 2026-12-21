namespace TagsCloudContainer.Core.Common;

public static class EnumerableExtensions
{
    public static T[] NonEmptyOrDefault<T>(this IEnumerable<T>? values, T defaultValue)
    {
        var items = values?.ToArray();
        return items is { Length: > 0 } ? items : [defaultValue];
    }
}
