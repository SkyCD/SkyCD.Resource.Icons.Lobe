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

The project declares no package or project references, so the assembly depends only on the base class library: no UI
framework, host, or plugin SDK comes with it. The artwork is embedded rather than left on disk, as manifest resources
named after their collection and file name (`svg/deepl-color.svg`, `png/dark/…`, `webp/light/…`, `avatars/…`), so a
program finds a logo offline through the two members shown under [Usage](#usage). Only stable Lobe Icons tags are
mirrored, which makes a package version name an exact artwork set, and the `upstream/lobe-icons` submodule pins the
revision that set came from: the `RequireLobeIcons` target fails a build or pack without it, and the upstream `LICENSE`
is packed at `licenses/lobe-icons/LICENSE`.

## Installation

### From NuGet.org

```sh
dotnet add package SkyCD.Resource.Icons.Lobe --version 6.21.0.2
```

The fourth version component identifies a packaging update to the same Lobe Icons release. Every published version, including packaging revisions, has a `v<version>` git tag and a GitHub release on the commit that produced it.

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

The `Build and publish` workflow runs these steps on `ubuntu-latest`, `windows-latest`, and `macos-15` (ARM64)
with `fail-fast: false`, installing the .NET SDK through `actions/setup-dotnet@v5` at the version that
workflow pins, because there is no `global.json`. A `required-checks` job fails unless every platform passed,
The publish job uses NuGet.org Trusted Publishing. Run **Build and publish** on `main` with `existing_tag` to publish an existing GitHub release to NuGet.org.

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
  `VersionPrefix`, tags the revision, and publishes only after all three platforms pass. A manual run with
  `existing_tag` and `package_revision` publishes a fourth-component packaging revision and tags and releases that
  version on the commit that built it.
- Fix something: open an issue first if none covers it, then branch from `main` as `<issue>-<short-slug>`.
- Commit messages begin with `[<issue-number>]`, for example `[5] Check for upstream Lobe Icons releases weekly`.
- Pull requests target `main`, start with `Fixes #<issue-number>: <issue title>`, and list the
  commands from [Testing & Quality](#testing--quality) that you ran. Before committing, run
  `dotnet format SkyCD.Resource.Icons.Lobe.csproj --verify-no-changes`.
- Any new NuGet dependency must pass the SkyCD license gate; permissive licenses pass and
  GPL/LGPL/AGPL, SSPL-1.0 and CC-BY-NC are rejected. See
  https://github.com/SkyCD/SkyCD/blob/main/docs/legal/dependency-policy.md.

## Third-party licenses

| Component | Role here | License | Upstream |
| --- | --- | --- | --- |
| [Lobe Icons](https://github.com/lobehub/lobe-icons) | the embedded SVG, PNG, WebP, and avatar artwork | MIT | lobehub/lobe-icons |

The project references no packages, so the mirrored artwork is the only third-party content. The `LICENSE`
at the pinned submodule revision is the MIT license headed "Copyright (c) 2023 LobeHub", which the upstream
README repeats, and `THIRD-PARTY-NOTICES.md` records that; the file is packed at `licenses/lobe-icons/LICENSE`,
so the artwork ships with its own notice. Brand names and marks belong to their owners, and using a mark is
subject to the applicable brand guidelines.