---
name: folder-architecture
description: >-
  Decides where new files go and how to organize or refactor the folder layout
  of a Unity project (Assets/_Project and Documentation/). Use when organizing
  folders, deciding where scripts, prefabs, data or assets belong, adding a
  feature module, moving Markdown out of Assets, or when the user mentions
  pastas, organização, estrutura do projeto, or Project window layout.
---

# Folder architecture

The layout is a **hybrid map**: partly by resource type (art, scenes, UI, data) and partly by **feature** (modules). That mix suits mid-size Unity projects: no giant script dump, and no over-fragmenting of pure visuals or scenes.

Analogy: a restaurant kitchen. *Core* is management and shared processes, *Modules* are the stations, *Data* is the recipe cards, *Art* and *UI* are plating and the menu.

## Hard rules

1. **Game content** lives under `Assets/_Project/`. The underscore sorts it above third-party package folders, so the Project window stays clean. Do not put day-to-day game work loose under `Assets/` root; anything else at the root is third-party or not yet folded in.
2. **Markdown, WIP notes and research** live under `Documentation/` at the project root, **never** under `Assets/` (Unity would import them and clutter the Project window).
3. Prefer hybrid organization: by resource type (Art, UI, Scenes) and by feature under `Modules/` when the code/asset set is a gameplay slice.

## `Assets/_Project/`

```
Assets/
└── _Project/
    ├── Art/
    ├── Core/
    ├── Data/
    │   ├── ScriptableObjects/
    │   └── Settings/
    ├── Modules/
    ├── Scenes/
    └── UI/
```

| Folder | Purpose |
|--------|---------|
| `Art/` | Shared or cross-cutting visuals and audio (environments, global VFX, audio not tied to one module). Subdivide by domain when volume grows. Provides assets that prefabs in Modules and Scenes reference; holds no gameplay logic. Do not park feature-specific animation assets here. |
| `Core/` | Cross-cutting coordination: game loop rules, global events, pooling, shared services. Modules query or react to Core. Not a dump: if only one feature needs it, keep it in that module. |
| `Data/` | Design data: `ScriptableObjects/` (type subfolders when volume grows) for numbers and lists (health, speed, rewards, spawn composition), `Settings/` for input, pipeline, etc. Modules and managers read Data; balancing should not require rewriting logic. |
| `Modules/` | Gameplay slices, one subfolder per feature. Scripts, prefabs, and animation assets owned by that feature (clips, controllers, rigs used only by it). Optional `Scripts/`, `Prefabs/`, `Animations/`. |
| `Scenes/` | Hierarchy, lighting, volumes and flow (menu → level). Keep test/stress scenes separate so shipping scenes stay clean. |
| `UI/` | HUD, reusable widgets and screens. UI reacts to game state through Core and Modules; it should not alone define critical rules. Subfolders (`HUD/`, `Common/`, `Screens/`) are optional by project size. |

Feature-named subfolders appear when those features exist; do not create empty ones in advance.

## Where does this file go?

- **Balance numbers, ScriptableObject definitions, tunable lists** → `Data/`, usually `ScriptableObjects/`, with type subfolders when large.
- **Prefab + scripts for one gameplay area** → `Modules/<ModuleName>/`.
- **Animations for a specific feature** → inside that module (e.g. `Animations/`), not `Art/`.
- **Shared pool or whole-game orchestration** → `Core/`.
- **Something only one feature cares about** → that feature's module, not `Core/`.
- **Markdown spec, research, plan or architecture note** → `Documentation/`, never `Assets/`. See `.claude/rules/documentation.md`.

## Maintenance principles

- One kind of decision per layer: numbers in `Data`, game-wide orchestration in `Core`, feature behavior in `Modules`.
- Prefabs stay next to the domain (the module or folder for that feature); document the convention when you introduce a new pattern.
- Keep experiments in clearly marked scenes or subfolders so shipping scenes stay clean.
