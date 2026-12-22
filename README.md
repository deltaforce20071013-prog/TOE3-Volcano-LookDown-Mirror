# TOE3 Volcano Look-Down Mirror

A research prototype for a **right-upper, downward-facing blind-spot mirror** concept for Truckers of Europe 3 (TOE3), targeting the user's reported game version **0.9.86** and Volcano truck.

## Compatibility status

**This is not an installable TOE3 DLC or a confirmed working game mod.** The Unity C# script in `Prototype/` demonstrates the rendering technique only: a secondary camera renders a downward-facing view into a RenderTexture, displayed on a mirror surface.

For this to work inside TOE3, the game must expose a supported way to add a mirror surface, create/configure a secondary camera, render it to a texture, and load the changes in the target version. A public, supported TOE3 modding/camera API for version 0.9.86 has not been confirmed. Do not install modified APKs or unknown patchers. A Unity prototype cannot simply be copied into the game's files.

## Intended mirror view

- Mount: high on the right side of the cab.
- Aim: steeply downward and slightly outward.
- Target: road surface, front-right wheel area, and curb/road edge beside the front-right corner.
- Purpose: show the low front-right blind spot, not replace the ordinary right-side mirror.

## Repository layout

- `Prototype/LookDownMirrorCamera.cs`: Unity-side rendering proof of concept.
- `Docs/COMPATIBILITY.md`: feasibility and testing notes.

**Current status: prototype only; TOE3 integration unverified.**


## Phone-friendly visual demo

Open the GitHub Pages demo (after enabling Pages with the `main` branch and `/` root) to inspect the mirror angle on a phone. It uses a simplified truck model and a second camera; it is not connected to TOE3.

- `index.html`: demo page
- `style.css`: mobile layout
- `demo.js`: 3D scene and secondary mirror camera
- `Docs/RESEARCH.md`: public compatibility research
