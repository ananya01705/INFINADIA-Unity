# INFINADIA — Unity 6 prototype

A native Unity implementation track for INFINADIA. This repository is intentionally separate from the original React/Three.js project and from the Unreal prototype.

## Current scope
- Four mystery case packs in `SharedData/cases.json`.
- C# case/evidence/theory models and dependency-aware progression.
- A lightweight runtime manager that can load a case JSON TextAsset and expose unlocked evidence.
- No third-party art, paid assets, cloud secrets, or copied game assets are included.

## Open in Unity
1. Install Unity 6 LTS (or a compatible Unity 6 editor).
2. Clone this repository.
3. Create/open a Unity project using this folder as its project root.
4. Ensure `Assets/INFINADIA/SharedData/cases.json` is imported as a TextAsset.
5. Add `INFINADIACaseManager` to an empty GameObject and assign the JSON TextAsset in the Inspector.
6. Press Play; the manager loads the first case and logs currently available evidence.

This is a gameplay foundation, not yet a finished 3D level. The next local step is to create a URP scene, player controller, interactable evidence objects, and UI.

## Architecture
- `Assets/INFINADIA/Scripts/CaseModels.cs`: serializable data model.
- `Assets/INFINADIA/Scripts/CaseProgression.cs`: dependency and theory evaluation.
- `Assets/INFINADIA/Scripts/INFINADIACaseManager.cs`: Unity runtime entry point.
- `Assets/INFINADIA/SharedData/cases.json`: engine-neutral narrative content.

## Shared backend direction
Both engine clients should eventually use the same Supabase project through a small authenticated API layer. Do not place Supabase service-role keys in either client. Player saves should be keyed by both user and case ID.
