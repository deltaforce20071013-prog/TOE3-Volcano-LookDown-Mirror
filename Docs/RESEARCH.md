# Research notes: TOE3 support and camera feasibility

Research checked: 2026-12-23.

## Findings

1. The public Apple App Store version history lists TOE3 version 0.90.87 and earlier entries, and lists a virtual side-mirror feature as having been added in version 0.44. This confirms the game has had a built-in virtual side-mirror feature, but it does **not** document a public API for adding arbitrary new mirror cameras. Source: https://apps.apple.com/us/app/truckers-of-europe-3/id1630315603
2. The community project TOE3 Stormline describes itself as an Android reverse-engineering project and explicitly says its reviewed compatibility target is game 0.7.64 / build 193. It uses native hooks and JNI. That is not a supported extension API and does not establish compatibility with 0.9.86 or 0.90.87. Source: https://github.com/ardzz/truckers-of-europe-3-mod
3. The user's installed target was previously reported as 0.9.86. Public version labels vary by platform/source, so the exact Android build must be confirmed from the user's installed game before any compatibility claim.

## Decision

Do not label the current Unity script as an installable mod or DLC. Do not patch, re-sign, or redistribute the game APK. First validate the mirror camera geometry in the browser demo in this repository. Actual integration requires a documented/authorized modding path or developer support for the target build.

## Desired view

- Mirror mount: upper right side of the Volcano cab.
- Camera aim: down and slightly outward.
- Visible area: front-right wheel, nearby road surface, and road edge.
- This is a dedicated low blind-spot view, not the normal right side mirror.

## Next gate

Confirm the exact Android game version shown on the user's device and determine whether the developer provides a supported modding interface. Until then, the browser demo is only a visual/optical prototype.
