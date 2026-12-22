# Volcano Blind-Spot Mirror DLC — prototype package

**Target:** Truckers of Europe 3 Android, user-reported version 0.9.86  
**Vehicle:** Volcano  
**Package status:** Prototype specification; not installable in TOE3.

## Included mirrors

1. **Front Down Mirror** — high front-cab mount, angled down toward the ground immediately ahead of the front bumper.
2. **Right Down Mirror** — high right-cab mount, angled down/outward toward the front-right wheel and road edge.

Each mirror requires its own camera and render texture. The two camera definitions are in `manifest.json`.

## Why this is not yet an installable DLC

The repository has no confirmed official TOE3 DLC/mod loader format or public API for adding vehicle-mounted cameras in version 0.9.86. A JSON manifest cannot make the game load new content by itself. The Unity component also needs to be attached to the actual Volcano vehicle prefab and its mirror surfaces.

## Safe integration gate

Before packaging for the game, confirm a developer-supported content pipeline or official mod loader for the exact Android build. Until then, this folder is the DLC source/specification and the browser demo is only a visual test. It does not modify the game APK, OBB, or saved data.

## Files

- `manifest.json` — package metadata and independent camera settings.
- `TwoMirrorRig.cs` — Unity-side rendering component for two mirror surfaces.
