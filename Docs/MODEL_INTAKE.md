# 3D Model Intake and Validation

## Current model asset

The project owner has uploaded `scene.gltf` to GitHub Release `v1.0.0`.

- Release asset: [scene.gltf](https://github.com/deltaforce20071013-prog/TOE3-Volcano-LookDown-Mirror/releases/download/v1.0.0/scene.gltf)
- Reported asset size: 35,621,129 bytes
- SHA-256 recorded by GitHub: `a92f01815b69934ec834c090c7e21e7027d8ddf355ebf5980dfe983fb70eb6c8`
- Inspection status: **not yet inspected**. The GitHub release currently exposes only this one asset.

A single-file release does not prove that the glTF is self-contained. A glTF file can reference external buffer and image files, or embed data using data URIs.

## Required intake package

Upload one ZIP archive of the complete exported model source folder as an additional asset to the same release. Preserve the folder structure. Include:

- the main `.gltf` file;
- every referenced `.bin` file, if any;
- every referenced texture/image file;
- any other files referenced by the glTF JSON.

Do not rename referenced files unless the URI values inside the glTF are updated to match. Do not upload only the textures folder.

## Validation sequence

1. Read the glTF JSON and inspect its `asset.version`, `buffers`, `images`, `scenes`, and `nodes` sections.
2. Resolve each non-data URI relative to the glTF file location and confirm the referenced asset exists in the ZIP.
3. Check that the model has a valid scene, meshes, materials, and texture references.
4. Check scale, orientation, and origin before camera placement.
5. Create a browser preview using the real model only after all dependencies are available.
6. Calibrate the front-down and right-down mirror positions against the actual cab geometry.
7. Record performance and visual test results separately. A browser preview is not proof of compatibility with TOE3.

## Important compatibility boundary

This repository currently contains a standalone visual demo and Unity source prototypes. It is **not an installable TOE3 DLC**. No supported public custom-camera/DLC interface for Android TOE3 0.9.86 has been verified. Do not label the package installable or game-compatible until an authorized integration route is confirmed and tested in-game.

## Current checklist

- [x] Main `scene.gltf` uploaded to Release `v1.0.0`
- [ ] Complete source-folder ZIP uploaded
- [ ] glTF JSON inspected
- [ ] External buffers and textures resolved
- [ ] Real-model browser preview verified
- [ ] Mirror placement calibrated on actual cab
- [ ] TOE3 integration route confirmed
- [ ] In-game test completed
