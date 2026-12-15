# Studio Collections 1.0.3

**Maintainer: [floxiby](https://github.com/floxiby)** · GPL-3.0-only · Jellyfin 12.4 / .NET 10

[Documentation française](README.fr.md) | [Release history](CHANGELOG.md) | [Security review](SECURITY-REVIEW.md)

Studio Collections adds customizable production-studio groups to the top of the Jellyfin web home screen. Combine multiple studio IDs in one card, choose logos, colors and hover videos, and open the native movie/series list. Optional counts and empty-group filtering use the signed-in user's accessible library. Random ordering never changes the saved group order.

## Easy installation (recommended)

**No compilation is needed.** Install and enable JavaScript Injector separately (use the JavaScript Injector plugin compatible with your Jellyfin server).

1. Open **Jellyfin Dashboard > Plugins > Repositories > Add**.
2. Enter name `Studio Collections` and repository URL:

   `https://raw.githubusercontent.com/floxiby/Studio-Collections---Jellyfin/main/manifest.json`

3. Save, open the **Catalog**, select **Studio Collections** and click **Install**.
4. Restart Jellyfin, then open the Studio Collections plugin settings to configure your groups.

[Download the public release](https://github.com/floxiby/Studio-Collections---Jellyfin/releases/tag/v1.0.3). The binary is compiled in GitHub Actions without any third-party studio logos/videos.

## Manual installation / source build (Windows)

Install and enable JavaScript Injector. Install the .NET 10 SDK for building. Extract the source archive, optionally copy your own licensed `presets` directory, then run in PowerShell:

```powershell
dotnet restore
dotnet build -c Release
```

Stop Jellyfin. Back up the previous plugin directory **outside** the plugins directory. Keep the existing XML configuration and `StudioCollectionsMedia` data directory. Copy only `bin/Release/net10.0/Jellyfin.Plugin.StudioCollections.dll`, `meta.json`, `thumb.png` and `icon.png` into a new `StudioCollections_1.0.3.0` directory under the Jellyfin plugins directory (typically `%ProgramData%\Jellyfin\Server\plugins`). Restart Jellyfin and refresh the browser with Ctrl+F5. The plugin registers its loader with JavaScript Injector automatically.


## External presets without recompiling (1.0.1)

After catalog installation, create a **presets** folder beside the installed DLL, e.g.:

    C:\ProgramData\Jellyfin\Server\plugins\Studio Collections_1.0.3.0\presets\

Copy supported preset filenames directly into that folder: for example disney.webp, disney.mp4, marvel-studios.webp and marvel-studios.mp4. Logos must be WEBP; videos MP4. No rebuild or server restart is needed after copying; refresh the browser (Ctrl+F5). The actual plugin version directory may differ.

**Recommended for updates:** use StudioCollectionsMedia/presets under Jellyfin's DataPath (typically C:\ProgramData\Jellyfin\Server\StudioCollectionsMedia\presets\ on Windows, but the path depends on installation). Lookup priority: beside DLL, persistent DataPath, embedded resources. Versioned plugin directories may be replaced during upgrades.

Third-party media are not bundled in public releases. Only add media you are allowed to use.


**1.0.2 fix:** also searches `C:\ProgramData\Jellyfin\Server\StudioCollectionsMedia\presets\` when Jellyfin's DataPath points into a child directory. Administrators can inspect `/StudioCollections/admin/preset-diagnostics` on their server to see which folders and preset files were detected.

## Configuration

Open Dashboard > Plugins > Studio Collections > Settings. Create groups, select associated studios, choose preset/local/HTTPS media or no media, and set colors. Reorder groups by dragging or using the arrows. Save changes. General settings control the section title, hover videos, counts, random order and empty-group filtering. Counts and filtering use native API requests and a short per-user memory cache. API errors do not hide groups.

## Backup and recovery

The Backup tab exports JSON or a ZIP containing saved configuration and local media. Presets and caches are excluded. To restore, back up current data, import `configuration.json` and save, stop Jellyfin, then copy the archive's `media/` contents into `StudioCollectionsMedia` under Jellyfin's DataPath. Restart and verify. ZIP restoration is manual; do not overwrite existing data without a backup.

## Metadata and distribution

The local thumbnail is `thumb.png` (1280 × 720); `meta.json` references it via `imagePath`. The developer is floxiby. A manually installed plugin can still show an empty native catalog description or unknown repository because Jellyfin fetches catalog details from a repository. The source repository is https://github.com/floxiby/Studio-Collections---Jellyfin. The [public Jellyfin catalog manifest](manifest.json) now references a compiled GitHub Release and its exact MD5 checksum. The release is built automatically with GitHub Actions. See `RELEASING.md` for release maintenance. See `RELEASING.md`.

## Security and credits

See SECURITY-REVIEW.md for the previous static review and remaining limitations. Local media URLs are publicly readable; do not upload confidential files. Code is GPL-3.0-only; see LICENSE. Inspired by ParticularFlix-JMSFusion (https://github.com/hebolysouza/ParticularFlix-JMSFusion), including the multi-studio navigation shim. Third-party preset media are never bundled by default. To use media from another project, verify the applicable license and trademark rights before distributing them. Do not publish a binary containing those assets without checking rights. The 1.0.0 build and runtime must be validated on the target server. Preset media are not bundled in the public source and are excluded from clean CI builds.

## Code and assets

This repository contains source code under GPL-3.0-only. It does **not** redistribute third-party studio logos or videos. To use presets with a personal build, copy media you are allowed to use to `presets/` before running `dotnet build`. Build without that folder to obtain a preset-free DLL. Upload your own media through the admin interface. The source references the GPL-licensed ParticularFlix-JMSFusion implementation for compatible multi-studio navigation.