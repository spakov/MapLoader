# Releasing

1. On a branch, bump `Version` in `MapLoader/manifest.json` and add a matching
   `## <version>` entry to `release-notes.md`. Release notes are shown to
   players on Nexus Mods, so keep them player-facing.
2. Open a PR and merge it to `main` once the `validate` check passes.
3. On an up-to-date `main`, run `./release.sh`. It checks the above, builds
   the release zip (this needs the game and SMAPI installed), then tags,
   pushes the tag and publishes a GitHub release with the zip attached.
4. Publishing the release triggers the `nexus` workflow, which uploads the zip
   to Nexus Mods as a new version of the main file, with the release notes as
   its changelog.

## First Nexus Mods release

The Nexus Mods upload API only updates existing mods, so the first time:

1. Create the mod page and upload the zip from the GitHub release by hand.
2. Add `"UpdateKeys": [ "Nexus:<mod id>" ]` to `MapLoader/manifest.json` and
   put the link in the README's "Mod details" section.
3. In the GitHub repository settings, under Secrets and variables → Actions,
   add the `NEXUSMODS_API_KEY` secret and the `NEXUS_MOD_ID` and
   `NEXUS_FILE_ID` variables. See `.github/workflows/nexus.yml` for where to
   find each.

From then on, releases upload automatically. To retry an upload, run the
`nexus` workflow by hand with the release tag.
