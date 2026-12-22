# Two-mirror prototype test plan

## Scope

This plan validates the Unity source prototype only. It does not claim that the component can be loaded by Truckers of Europe 3 (TOE3).

## Required scene objects

- A vehicle root transform matching the actual Volcano cab orientation.
- Two separate Camera objects: Front Down and Right Down.
- Two mirror-surface Renderer objects with a shader that accepts a texture through `_MainTex` or `_BaseMap`.
- A road/ground surface and a visible front-right wheel in the test scene.

## Setup checks

1. Confirm the vehicle root's forward, right, and up axes.
2. Assign each camera and its matching mirror Renderer in the Inspector.
3. Put both mirror display surfaces on a dedicated Unity layer (for example, `MirrorSurface`). Select that layer in the component's `mirrorSurfaceLayers` field. The component removes those layers from both mirror cameras' culling masks to prevent recursive mirror-in-mirror rendering.
4. Start with 256×256 textures on mobile; increase to 512×512 only if the image remains clear and performance is acceptable.
5. Set `renderEveryNFrames` to 2 as the initial mobile setting. Use 1 only if smoother updates are needed and the device can sustain them.

## Independent mirror fallback

- Test with both mirror entries assigned: both feeds should initialize.
- Temporarily leave one mirror Camera or Renderer unassigned in the Unity test scene: the other mirror should continue working and a warning should identify the unavailable side.
- Leave both entries unassigned: the component should disable itself and report an error.

## Visual acceptance checks

### Front Down

- The image includes the road immediately ahead of the front bumper.
- The bumper itself does not occupy most of the image.
- The horizon is not the main subject; the view is deliberately downward.
- Steering left and right does not detach the camera from the cab.

### Right Down

- The image includes the front-right wheel area and road edge.
- The truck body does not fully block the view.
- The camera remains attached to the right side of the cab while steering.
- The view does not show the mirror surface itself.

## Performance checks

- Test both mirrors together, not separately only.
- Compare 256×256 and 512×512 texture sizes.
- Compare render cadence 1 and 2.
- Watch for frame-rate drops, overheating, and unstable camera updates.
- Prefer the lowest resolution and update rate that remain readable.

## Pass/fail record

Record each item as PASS, FAIL, or NOT TESTED:

| Check | Result |
|---|---|
| Front Down shows ground ahead of bumper | NOT TESTED |
| Front Down works when Right Down is unassigned | NOT TESTED |
| Right Down shows wheel area and road edge | NOT TESTED |
| Right Down works when Front Down is unassigned | NOT TESTED |
| No recursive mirror image | NOT TESTED |
| Mirror surfaces excluded by `mirrorSurfaceLayers` | NOT TESTED |
| Cameras stay attached while vehicle moves | NOT TESTED |
| Two mirrors render together without major slowdown | NOT TESTED |
| Tested in TOE3 Android 0.9.86 through an authorized integration | NOT TESTED |

## Integration gate

A real TOE3 DLC remains blocked until an authorized extension/mod-loading route for the exact Android game build is documented and the game exposes the vehicle prefab and secondary-camera rendering surfaces. Do not treat this source package or its JSON manifest as an installable game add-on.
