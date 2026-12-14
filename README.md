# INFINADIA — Unity 6 prototype

A native Unity implementation track for INFINADIA. This repository is intentionally separate from the original React/Three.js project and from the Unreal prototype.

## Editor baseline
- Recommended editor: Unity 6.0 LTS `6000.0.85f2`.
- The pinned editor version is recorded in `ProjectSettings/ProjectVersion.txt`.
- Open with the pinned version where possible; avoid upgrading the project to another editor release until compatibility has been checked.

## Current scope
- Four mystery case packs in `Assets/INFINADIA/SharedData/cases.json`.
- C# case/evidence/theory models and dependency-aware progression.
- A lightweight runtime manager that can load a case JSON TextAsset and expose unlocked evidence.
- No third-party art, paid assets, cloud secrets, or copied game assets are included.

## Open in Unity
1. Install Unity 6.0 LTS `6000.0.85f2` using Unity Hub.
2. Clone this repository.
3. Add/open this folder in Unity Hub as a project.
4. Allow Unity Package Manager to resolve the dependencies in `Packages/manifest.json`.
5. Ensure `Assets/INFINADIA/SharedData/cases.json` is imported as a TextAsset.
6. Add `INFINADIACaseManager` to an empty GameObject and assign the JSON TextAsset in the Inspector.
7. Press Play; the manager loads the first case and logs currently available evidence.

This is a gameplay foundation, not yet a finished 3D level. The next local step is to create a URP scene, player controller, interactable evidence objects, and UI. The project has not yet been validated by opening and compiling it in the Unity Editor.

## Architecture
- `Assets/INFINADIA/Scripts/CaseModels.cs`: serializable data model.
- `Assets/INFINADIA/Scripts/CaseProgression.cs`: dependency and theory evaluation.
- `Assets/INFINADIA/Scripts/INFINADIACaseManager.cs`: Unity runtime entry point.
- `Assets/INFINADIA/SharedData/cases.json`: engine-neutral narrative content.

## Shared backend direction
Both engine clients should eventually use the same Supabase project through a small authenticated API layer. Do not place Supabase service-role keys in either client. Player saves should be keyed by both user and case ID.
