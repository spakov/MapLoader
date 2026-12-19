#!/usr/bin/env bash
# Builds a release and publishes it to GitHub. Publishing triggers the nexus
# workflow, which uploads the zip to Nexus Mods (once configured).
#
# The build needs the game installed, so it can't run in GitHub Actions.
#
# Usage: ./release.sh
set -euo pipefail
cd "$(dirname "$0")"

Manifest=MapLoader/manifest.json
ReleaseNotes=release-notes.md

die() { echo "error: $*" >&2; exit 1; }

command -v dotnet > /dev/null || die "dotnet not found"
command -v gh > /dev/null || die "gh not found"
command -v jq > /dev/null || die "jq not found"

Version=$(jq -r .Version "$Manifest")
Tag="v$Version"

[ "$(git branch --show-current)" = main ] || die "not on main"
[ -z "$(git status --porcelain)" ] || die "working tree not clean"
git fetch --quiet origin
[ "$(git rev-parse HEAD)" = "$(git rev-parse origin/main)" ] || die "main is not in sync with origin/main"
grep -Fxq "## $Version" "$ReleaseNotes" || die "no '## $Version' entry in $ReleaseNotes"
! git rev-parse --quiet --verify "refs/tags/$Tag" > /dev/null || die "tag $Tag already exists"

Notes=$(awk -v heading="## $Version" '/^## / { inside = ($0 == heading); next } inside && NF' "$ReleaseNotes")

dotnet build MapLoader/MapLoader.csproj -c Release -p:EnableModDeploy=false
Zip="MapLoader-$Version.zip"
cp "MapLoader/bin/Release/net6.0/MapLoader $Version.zip" "$Zip"
trap 'rm -f "$Zip"' EXIT

echo
echo "Release $Tag with $Zip and these notes:"
echo "$Notes"
read -rp "Tag, push, and publish? [y/N] " answer
[ "$answer" = y ] || die "aborted"

git tag -a "$Tag" -m "Map Loader $Version"
git push origin "$Tag"
gh release create "$Tag" "$Zip" --title "Map Loader $Version" --notes "$Notes"
