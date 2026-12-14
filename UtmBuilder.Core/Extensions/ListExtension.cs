namespace UtmBuilder.Core.Extensions;

public static class ListExtension
{
    public static void AddIfNotNull(this List<string> list, string key, string? value)
    {
        if (!string.IsNullOrEmpty(key))
            list.Add($"{key}={value}");
    }
}