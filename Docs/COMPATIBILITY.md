# Compatibility and feasibility notes

## Target
- Game: Truckers of Europe 3
- User-reported version: 0.9.86
- Vehicle: Volcano truck

## Desired behavior
A separate camera mounted high on the cab's right side, angled downward and outward, showing the front-right low blind spot in real time.

## What the prototype demonstrates
1. Create a secondary Unity Camera.
2. Render it into a RenderTexture.
3. Assign that texture to a mirror Renderer.
4. Update the camera pose relative to the vehicle.

## What it does not demonstrate
It does not prove TOE3 permits runtime component injection, custom vehicle assets, custom camera rendering, or user-installed content. It is not an APK patch, plugin package, or installable DLC.

## Next technical gate
Establish whether the exact game build exposes an official mod loader, supported asset pipeline, or documented extension API. If none exists, keep development to a standalone Unity demonstration and do not modify or redistribute the game APK.
