# Unity source package

This folder follows the Unity Package Manager source layout.

## Import into a Unity project

1. Use a Unity project that you own or are authorized to modify.
2. In Package Manager, choose **Add package from disk** and select this folder's `package.json`.
3. Add the `TwoMirrorRig` component to the vehicle root.
4. Assign two separate Camera objects and two mirror-surface Renderer objects in the Inspector.
5. Calibrate each mirror's local position and rotation against the actual vehicle prefab.

## Default camera intent

- Front Down: view the ground immediately ahead of the front bumper.
- Right Down: view the front-right wheel area and road edge.

## TOE3 limitation

This package is source code for a Unity project. It does not create a TOE3 DLC archive, does not include the Volcano game model, and cannot be loaded by TOE3 unless the exact game build has a supported mod/plugin interface. No such interface is confirmed for Android 0.9.86.
