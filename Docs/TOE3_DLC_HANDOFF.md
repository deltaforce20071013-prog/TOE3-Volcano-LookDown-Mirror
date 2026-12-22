# TOE3 DLC handoff and packaging gate

## Intended deliverable

A two-camera blind-spot mirror feature for the Volcano truck in Truckers of Europe 3 Android, targeting the owner's reported version 0.9.86.

- Front Down: displays the close ground area immediately ahead of the bumper.
- Right Down: displays the front-right wheel area and road edge.

## What is prepared in this repository

- A Unity Package Manager source component in `UnityPackage/`.
- A prototype mirror specification in `DLC/manifest.json`.
- A mobile-oriented rendering setup with independent camera feeds, configurable render cadence, texture size, and mirror-surface layer exclusion.
- A phone-friendly browser demo with adjustable camera placement.
- Model intake and visual/performance test documentation.

## What is not yet possible to package honestly

There is no verified TOE3 Android 0.9.86 add-on format, official mod loader, or documented public API in this project. Therefore, the files here cannot currently be converted into a genuine game-installable DLC just by renaming or zipping them.

The Unity package is importable source for an authorized Unity project. It is not an Android game plugin and does not automatically attach itself to TOE3.

## Required integration inputs

A game-supported integration route must provide all of the following:

1. The official add-on package format and loader entry point for the exact game build.
2. A documented way to reference or extend the Volcano vehicle prefab.
3. A way to create two secondary cameras and render their outputs to textures.
4. A way to bind the two textures to visible mirror surfaces.
5. Permission to distribute the resulting add-on and any referenced vehicle assets.

If any of these are unavailable, keep the deliverable as a standalone prototype rather than modifying the game installation.

## Release contents when a supported route exists

The final release should contain:
- the game-loader manifest in its documented format;
- compiled or source plugin files as required by that loader;
- mirror surface/material assets;
- configuration for both camera positions and angles;
- compatibility declaration for the exact TOE3 build;
- a test report from a real device.

Do not publish the current prototype as installable DLC. Its status must remain `prototype_not_installable` until real in-game testing succeeds.

## Acceptance checklist

- [ ] Official loader/API and package format confirmed for TOE3 Android 0.9.86
- [ ] Actual Volcano model and all dependencies validated
- [ ] Front Down camera aligned against the bumper and road
- [ ] Right Down camera aligned against the front-right wheel and road edge
- [ ] Both feeds visible simultaneously
- [ ] No recursive mirror rendering
- [ ] Stable frame rate and memory use on target Android device
- [ ] Install/uninstall procedure documented by the supported loader
- [ ] In-game test completed and recorded
