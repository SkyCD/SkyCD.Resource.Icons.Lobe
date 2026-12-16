[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Resource.Icons.Lobe?style=flat-square&label=license&color=blue&logo=opensourceinitiative&logoColor=white)](https://github.com/SkyCD/SkyCD.Resource.Icons.Lobe/blob/main/LICENSE)
[![Release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Resource.Icons.Lobe?style=flat-square&sort=semver&logo=github&logoColor=white&label=release&color=brightgreen)](https://github.com/SkyCD/SkyCD.Resource.Icons.Lobe/releases)
[![Build](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Resource.Icons.Lobe/ci.yml?style=flat-square&branch=main&logo=github&logoColor=white&label=build)](https://github.com/SkyCD/SkyCD.Resource.Icons.Lobe/actions/workflows/ci.yml?branch=main)
[![NuGet downloads](https://img.shields.io/nuget/dt/SkyCD.Resource.Icons.Lobe?style=flat-square&logo=nuget&logoColor=white&label=NuGet%20downloads)](https://www.nuget.org/packages/SkyCD.Resource.Icons.Lobe)
[![.NET](https://img.shields.io/badge/dynamic/xml?url=https%3A%2F%2Fraw.githubusercontent.com%2FSkyCD%2FSkyCD.Resource.Icons.Lobe%2Fmain%2FSkyCD.Resource.Icons.Lobe.csproj&query=%2F%2FTargetFramework%5B1%5D&label=.NET&color=512BD4&logo=dotnet&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/core/versions/)

# SkyCD.Resource.Icons.Lobe

This library holds the small brand logos an application shows next to a service name, such as the
DeepL or Microsoft mark in a translation provider picker. The artwork comes from the
[Lobe Icons](https://github.com/lobehub/lobe-icons) project, packed inside the program file as SVG,
PNG, WebP, and avatar images, so logos appear offline without visiting a website.

## Why this library?

- **Nothing to install alongside it.** The project declares no package or project references, so the
  assembly depends only on the .NET base class library; no UI framework, host, or plugin SDK appears.
- **The artwork ships inside the assembly.** The project embeds the six icon folders under
  `upstream/lobe-icons/packages` as manifest resources named after their collection and file name
  (`svg/deepl-color.svg`, `png/dark/…`, `webp/light/…`, `avatars/…`) instead of leaving them on disk.
- **One public type, two public members.** `LobeIcons.Keys` and `LobeIcons.Open(string)` are the
  whole surface, so a caller has no configuration object or provider to construct first.
- **The package version is the upstream version.** Only stable Lobe Icons tags that GitHub reports as
  neither draft nor prerelease are mirrored, so a package version names the exact artwork set.
- **Attribution is part of the build.** The `upstream/lobe-icons` submodule pins the exact revision, the
  `RequireLobeIcons` target fails a build or pack without it, and the upstream `LICENSE` is packed at
  `licenses/lobe-icons/LICENSE`.

## Installation

### From the SkyCD NuGet feed

```powershell
dotnet nuget add source https://nuget.pkg.github.com/SkyCD/index.json --name skycd
dotnet add package SkyCD.Resource.Icons.Lobe --version 6.21.0
```

GitHub Packages requires a token with the `read:packages` scope even for public packages, and a package
source mapping keeps that token only on the `skycd` source. The GitHub release body names the mirrored
Lobe Icons release and its pinned commit.

### From source

```sh
git clone https://github.com/SkyCD/SkyCD.Resource.Icons.Lobe
cd SkyCD.Resource.Icons.Lobe
git submodule update --init --depth 1
dotnet restore SkyCD.Resource.Icons.Lobe.csproj
dotnet pack SkyCD.Resource.Icons.Lobe.csproj -c Release -o artifacts
dotnet nuget add source "$PWD/artifacts" --name lobe-icons-local
```

The submodule is a real prerequisite: without it the build stops with "Lobe Icons is missing. Run git
submodule update --init." There is no lock file, and packing without `-p:Version` uses `VersionPrefix`.

## Usage

Ask for an embedded file by its case-sensitive key, `<collection>/<file name>`, using the upstream file name.

```csharp
using System.IO;
using SkyCD.Resource.Icons.Lobe;

using Stream? icon = LobeIcons.Open("svg/deepl-color.svg");
string svgMarkup = icon is null ? string.Empty : new StreamReader(icon).ReadToEnd();
```

Enumerate keys when a file name is not known in advance; `Keys` is already ordinal-sorted.

```csharp
using System.Linq;
using SkyCD.Resource.Icons.Lobe;

foreach (string key in LobeIcons.Keys.Where(k => k.StartsWith("avatars/", StringComparison.Ordinal)))
{
    Console.WriteLine(key);
}
```

`Open` throws `ArgumentNullException` for a null key and returns `null` for an empty, unknown, or wrongly
cased key, because matching is exact, and the stream it hands back is read-only and caller-owned. There is
no provider-name lookup: a consumer maps its own brand identifiers to keys and keeps a fallback for `null`.

## Testing & Quality

```sh
git submodule update --init --depth 1
dotnet restore SkyCD.Resource.Icons.Lobe.csproj
dotnet format SkyCD.Resource.Icons.Lobe.csproj --verify-no-changes --no-restore
dotnet pack SkyCD.Resource.Icons.Lobe.csproj -c Release --no-restore -p:Version=0.0.0-ci -o artifacts
dotnet restore tests/PackageVerification --source "$PWD/artifacts" -p:LobeIconsPackageVersion=0.0.0-ci
dotnet run --project tests/PackageVerification -c Release --no-restore \
  -p:LobeIconsPackageVersion=0.0.0-ci -- upstream/lobe-icons/packages
```

The `Build and publish` workflow runs these steps on `ubuntu-latest`, `windows-latest`, and `macos-latest`
with `fail-fast: false`, installing the .NET SDK through `actions/setup-dotnet@v5` at the version that
workflow pins, because there is no `global.json`. A `required-checks` job fails unless every platform passed,
`publish` pushes the `.nupkg` to `https://nuget.pkg.github.com/SkyCD/index.json` before the tag and release.

There is no unit test project and no `dotnet test` step. `tests/PackageVerification` is a console app that
references the packed `.nupkg` instead of the project, so it inspects the shipped artifact: it walks the
six upstream folders, compares each file to `LobeIcons.Open(key)` by SHA-256, requires that stream to be
unwritable, requires `Keys` to equal the expected ordinal-sorted set, requires `Open` to return `null` for
a missing, wrongly cased, or empty key, and prints the verified count. Its workflow has no separate
license, SBOM, or dependency gate. The project file sets `Nullable` to `enable` and `VersionPrefix` to
`6.21.0`, declares `PackageLicenseExpression` `MIT`, and packs `LICENSE`, `THIRD-PARTY-NOTICES.md`, and the
upstream license; it carries no `PackageReference` or `ProjectReference` at all.

## Contributing

- Report a bug at https://github.com/SkyCD/SkyCD.Resource.Icons.Lobe/issues/new with the package version,
  the OS, and the key you asked for; for an icon missing in the app, use https://github.com/SkyCD/SkyCD.
- Ask for newer artwork by opening an issue. The workflow checks upstream every Monday at 06:17 UTC
  and can also be run manually from **Build and publish** on `main`. It updates the submodule, sets
  `VersionPrefix`, tags the revision, and publishes only after all three platforms pass.
- Fix something: open an issue first if none covers it, then branch from `main` as `<issue>-<short-slug>`.
- Commit messages begin with `[<issue-number>]`, for example `[5] Check for upstream Lobe Icons releases weekly`.
- Pull requests target `main`, start with `Fixes #<issue-number>: <issue title>`, and list the
  commands from [Testing & Quality](#testing--quality) that you ran. Before committing, run
  `dotnet format SkyCD.Resource.Icons.Lobe.csproj --verify-no-changes`.
- Any new NuGet dependency must pass the SkyCD license gate; permissive licenses pass and
  GPL/LGPL/AGPL, SSPL-1.0 and CC-BY-NC are rejected. See
  https://github.com/SkyCD/SkyCD/blob/main/docs/legal/dependency-policy.md.

This repository is MIT licensed, as stated in `LICENSE`.

## Third-party licenses

| Component | Role here | License | Upstream |
| --- | --- | --- | --- |
| [Lobe Icons](https://github.com/lobehub/lobe-icons) | the embedded SVG, PNG, WebP, and avatar artwork | MIT | lobehub/lobe-icons |

The project references no packages, so the mirrored artwork is the only third-party content. The `LICENSE`
at the pinned submodule revision is the MIT license headed "Copyright (c) 2023 LobeHub", which the upstream
README repeats, and `THIRD-PARTY-NOTICES.md` records that; the file is packed at `licenses/lobe-icons/LICENSE`,
so the artwork ships with its own notice. Brand names and marks belong to their owners, and using a mark is
subject to the applicable brand guidelines.
