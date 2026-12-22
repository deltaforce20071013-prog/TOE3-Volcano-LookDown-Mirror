# TOE3 Volcano Look-Down Mirror

A research prototype for two downward-facing blind-spot mirror concepts for Truckers of Europe 3 (TOE3), targeting the user's reported game version **0.9.86** and Volcano truck.

## Compatibility status

**This is not an installable TOE3 DLC or a confirmed working game mod.** The Unity C# scripts demonstrate the rendering technique only: secondary cameras render views into RenderTextures, displayed on mirror surfaces.

For this to work inside TOE3, the game must expose a supported way to add mirror surfaces, create/configure secondary cameras, render them to textures, and load the changes in the target version. A public, supported TOE3 modding/camera API for version 0.9.86 has not been confirmed. Do not install modified APKs or unknown patchers.

## Intended mirror views

- **Front down mirror:** mounted high at the front of the cab and aimed down over the front bumper, showing the close ground area immediately ahead.
- **Right down mirror:** mounted high on the right side of the cab and aimed down/outward, showing the front-right wheel area and road edge.
- Each view uses its own camera in the visual demo and Unity source prototype.

## DLC source package (prototype)

- `DLC/manifest.json`: package metadata and independent front/right mirror camera settings.
- `DLC/TwoMirrorRig.cs`: initial Unity-side two-camera RenderTexture prototype.
- `UnityPackage/`: reusable Unity Package Manager source component, including mobile render cadence and mirror-layer exclusion.
- `DLC/README.md`: package contents and integration requirements.
- `UnityPackage/README.md`: Unity import and setup notes.

This is source/specification for a prototype, not a game-loadable DLC archive. TOE3 0.9.86 support for external camera mods remains unconfirmed.

## Repository layout

- `Prototype/LookDownMirrorCamera.cs`: Unity-side rendering proof of concept.
- `Docs/COMPATIBILITY.md`: feasibility and testing notes.
- `Docs/RESEARCH.md`: public compatibility research.
- `Docs/TEST_PLAN.md`: visual, fallback, and performance test plan.
- `Docs/MODEL_INTAKE.md`: required 3D model files and validation sequence.

## 3D model status

The `scene.gltf` file has been uploaded to Release `v1.0.0`, but its JSON and dependencies have not yet been inspected. A complete ZIP of the exported source folder is still needed to verify external buffers and textures. See [Model intake guide](Docs/MODEL_INTAKE.md).

## Phone-friendly visual demo

Open the GitHub Pages demo (after enabling Pages with the `main` branch and `/` root) to inspect both camera angles on a phone. It currently uses a simplified truck model, not the actual Volcano model, and is not connected to TOE3.

- `index.html`: demo page with front and right mirror panels
- `style.css`: mobile layout
- `demo.js`: 3D scene and two independent mirror cameras

**Current status: visual prototype only; real-model preview and TOE3 integration unverified.**
