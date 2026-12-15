# Release procedure / Procédure de publication

The public release for **v1.0.0** was built, packaged and published by GitHub Actions. The manifest is updated only after the release ZIP is available.

- Public catalog URL: `https://raw.githubusercontent.com/floxiby/Studio-Collections---Jellyfin/main/manifest.json`
- Source repository: https://github.com/floxiby/Studio-Collections---Jellyfin
- GitHub Release: https://github.com/floxiby/Studio-Collections---Jellyfin/releases/tag/v1.0.0
- Pipeline: `.github/workflows/publish.yml`

### Future releases
1. Change `meta.json` version/changelog, `StudioCollections.csproj` version and integration pluginVersion consistently. Update the changelog and documentation.
2. Test the plugin on Jellyfin 12.4, including JavaScript Injector. Do not include third-party media in `presets/` or the public package.
3. Push to `main`. GitHub Actions compiles the code, checks JS syntax, creates `StudioCollections-<version>.zip`, publishes a GitHub Release at tag `v<major.minor.patch>` and commits the Jellyfin catalog `manifest.json`.
4. The workflow never overwrites an existing release. Version numbers must advance for new binaries. Before introducing another version, update the publisher to preserve previous version entries in the catalog.
5. Check the Release, CI logs, catalog MD5 checksum and installation in Jellyfin.

**FR :** La Release et le catalogue sont désormais publiés automatiquement. Pour une nouvelle version, incrémenter les versions du projet, mettre à jour le journal des modifications et pousser sur `main`. Le catalogue n'est mis à jour qu'après la publication de l'archive, sans médias tiers.
