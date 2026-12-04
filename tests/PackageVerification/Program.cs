using System.Security.Cryptography;
using SkyCD.Resource.Icons.Lobe;

var collections = new (string Directory, string Pattern, string Prefix)[]
{
    ("static-svg/icons", "*.svg", "svg"),
    ("static-png/light", "*.png", "png/light"),
    ("static-png/dark", "*.png", "png/dark"),
    ("static-webp/light", "*.webp", "webp/light"),
    ("static-webp/dark", "*.webp", "webp/dark"),
    ("static-avatar/avatars", "*.webp", "avatars"),
};

var expectedKeys = new List<string>();
foreach (var (directory, pattern, prefix) in collections)
{
    var files = Directory.GetFiles(Path.Combine(args[0], directory), pattern);
    if (files.Length == 0)
    {
        throw new InvalidDataException($"No upstream artwork found in {directory}.");
    }

    foreach (var file in files)
    {
        var key = $"{prefix}/{Path.GetFileName(file)}";
        expectedKeys.Add(key);
        using var expected = File.OpenRead(file);
        using var actual = LobeIcons.Open(key);
        if (actual is null || actual.CanWrite || !SHA256.HashData(expected).SequenceEqual(SHA256.HashData(actual)))
        {
            throw new InvalidDataException($"The embedded icon differs from the upstream file: {key}");
        }
    }
}

if (!LobeIcons.Keys.SequenceEqual(expectedKeys.Order(StringComparer.Ordinal)) ||
    LobeIcons.Open("svg/missing-icon.svg") is not null ||
    LobeIcons.Open("SVG/deepl.svg") is not null ||
    LobeIcons.Open("") is not null)
{
    throw new InvalidDataException("Unexpected icon keys or lookup behavior.");
}

Console.WriteLine($"Verified {expectedKeys.Count} embedded icons.");
