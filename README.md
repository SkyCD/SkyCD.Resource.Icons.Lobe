# SkyCD.Resource.Icons.Lobe

Static artwork from [Lobe Icons](https://github.com/lobehub/lobe-icons) for .NET 10.
The library embeds the complete upstream static icon and avatar collections and
works offline without JavaScript or third-party .NET dependencies.

| Artwork | Resource key example |
| --- | --- |
| SVG | `svg/deepl-color.svg` |
| PNG | `png/light/deepl-color.png` or `png/dark/deepl-color.png` |
| WebP | `webp/light/deepl-color.webp` or `webp/dark/deepl-color.webp` |
| Avatar | `avatars/deepl.webp` |

Use `LobeIcons.Keys` to enumerate the case-sensitive keys. `Open` returns a
read-only stream, or `null` for an unknown key. Dispose the stream after use.

```csharp
using SkyCD.Resource.Icons.Lobe;

using Stream? icon = LobeIcons.Open("svg/deepl-color.svg");
```

## Install

`dotnet add package SkyCD.Resource.Icons.Lobe --version 0.2.2 --source https://nuget.pkg.github.com/SkyCD/index.json`

## Build

```sh
git submodule update --init
dotnet pack SkyCD.Resource.Icons.Lobe.csproj -c Release -o artifacts
```

Update the `upstream/lobe-icons` submodule revision to refresh the collection.
See [third-party notices](THIRD-PARTY-NOTICES.md) for attribution.
