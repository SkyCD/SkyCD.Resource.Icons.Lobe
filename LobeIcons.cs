namespace SkyCD.Resource.Icons.Lobe;

/// <summary>Provides access to the static artwork embedded from Lobe Icons.</summary>
public static class LobeIcons
{
    /// <summary>Gets the case-sensitive keys of the packaged icons.</summary>
    public static IReadOnlyList<string> Keys { get; } =
        Array.AsReadOnly(typeof(LobeIcons).Assembly.GetManifestResourceNames().Order(StringComparer.Ordinal).ToArray());

    /// <summary>Opens an icon by key or returns null if the key is unknown. The caller owns the stream.</summary>
    public static Stream? Open(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return key.Length == 0 ? null : typeof(LobeIcons).Assembly.GetManifestResourceStream(key);
    }
}
