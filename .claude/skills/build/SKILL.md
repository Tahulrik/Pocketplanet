---
name: build
description: Use when Ulrik asks for a build, an APK or a version to try on a phone, wants to release a version or merge Development into master, or types /build. Makes the Android build, numbers the version, merges it into master and tags it there.
---

# Build and version

Builds and versions always go through the scripts, never by hand and never through File > Build Profiles.

## A build

- `tools/build` makes the Android build (release, with the debug menu for now); `tools/build dev` the one with the profiler and the error console. Release unless Ulrik asks for dev or is chasing an error. In the editor: **Pocket Planet > Build > Android** or **Android Dev**, which run the same script in a window of their own.
- It builds the main folder as it stands, with every session's unfinished work, in a private copy. The editor can stay open. Run it in the background: it waits for its turn in the Unity queue, and the first build imports the whole project.
- It lands in `Pocketplanet/Builds/Android` (git-ignored) as `Pocket Planet.apk` or `Pocket Planet dev.apk`. Check for `Build Android: Succeeded` and 0 errors, and give Ulrik the path.
- The scenes are the enabled ones of the build settings. The settings of the build (64-bit ARM, IL2CPP) are in the project settings. iPhone builds need a Mac.
- Another platform is a new entry in `Assets/Editor/GameBuild.cs` and a new word in `tools/build`.

## A version

A version is `major.minor.patch`: at the bottom left of the main screen, in the game's files (`bundleVersion`, read as `Application.version`) and as the tag `v…` on its merge into `master`. Only when Ulrik asks for a version or for a merge to `master`: `master` only changes this way.

1. Ask Ulrik whether it is major, minor or patch, unless he said so. The first version takes no word: it is the number `Development` carries.
2. `tools/release start major|minor|patch` sets up `.superpowers/sdd/release` from the pushed `Development` with the version committed, and prints how the last full test run went. If that was not green on this commit (skill `full-tests`), tell Ulrik what fails and get his go before step 4.
3. `.superpowers/sdd/release/tools/build` makes `Pocket Planet v….apk`.
4. `tools/release finish` refuses a version that is not built from its commit. It merges it into `master`, tags the merge, pushes both to GitHub together, and brings the number to `Development`, the main folder and the open editor. If it stops halfway, run it again.

Nothing is uploaded to a store or to itch.io (Ulrik, 2026-12-31: not for now).
