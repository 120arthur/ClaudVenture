---
paths:
  - "**/*.cs"
---

# C# code standards

Follow the official Unity style guide with the modifications below. For review checks, the `project-code-review` skill has the full checklist.

## Style

- Use `#region` blocks to separate code into logical sections.
- Do not use ternary operators; use `if/else`.
- PascalCase for public/protected members and classes; camelCase with `_` prefix for private fields; constants `ALL_UPPERCASE`. No `m_` or `k_` prefixes.
- Always declare the access modifier explicitly. Do not use `internal`: use `public` for members other classes need and `private` for everything else. `protected` is fine for inheritance hooks.
- Use auto-implemented properties by default. Add a backing field only when the property needs extra logic, and declare it next to the property.
- Only add `//` comments that are strictly necessary. No `<summary>` or other XML documentation comments.
- Write self-documenting code; extract complex conditionals into a method. Comment confusing, hacky or non-obvious logic thoroughly.
- Never make `MonoBehaviour` classes abstract. Flag any new direct `MonoBehaviour` inheritance that lacks a strong justification.
- Namespaces: no firm rule; stay consistent with the other files in the same folder.

## Member order

Constants → private fields → public fields/properties → properties with backing fields → lifecycle (`Awake`, `Start`, `OnEnable`/`OnDisable`, `OnDestroy`) → public methods → private methods → debug (`OnDrawGizmos`, editor-only). Mark each block with a `#region`.

## References

- Do not use `GameObject.Find`, `FindObjectOfType`, reflection-based lookups or any runtime search by name/type. Reference via `[SerializeField]`, or `GetComponent` cached from a known hierarchy. Use `[RequireComponent]` when a component must always be on the same `GameObject`.
- Resolve required references once, in `Awake` or a private `Init` called from it. If something required is missing, `Debug.LogError` and return. Do not `throw`, and do not re-check the same field in `Update` or in every public method.
- Do not use `throw` / `try/catch` in deterministic gameplay code; fail fast with `Debug.LogError`.
- Cache `GetComponent` results; never call it in runtime paths such as `Update`.
- No magic strings: use constants, enums or hashed animator IDs.

## Null checks

Before writing `if (x == null)`, `x?.`, `??` or a silent fallback, ask: can this actually be null at runtime?

- Do **not** check: a required `[SerializeField]` wired in the Inspector; a `[RequireComponent]`/`GetComponent` guaranteed by the prefab hierarchy; a field initialized in `Awake`/constructor before any use.
- Do check: an argument from outside (public parameter, external API return); a Unity reference that can be destroyed at runtime (`Destroy`, scene unload).
- Never use `?.` or `??` on Unity objects: they bypass Unity's overloaded null check.
- Do not null-check `Keyboard.current` or `Mouse.current` in gameplay input code; the Input System provides them in a normal Play Mode session.

## Inspector validation

Prefer Unity's attributes on the field (`[Min]`, `[Range]`, `[Tooltip]`, `[Header]`). Use `OnValidate()` for rules those cannot express: clamping against another field, auto-assigning a child component when the field is empty, refreshing gizmos or editor-only state. Do not duplicate in `OnValidate` what an attribute already enforces.

## Working style

- Be adversarial about unnecessary complexity; prefer the smallest implementation that satisfies the request.
- Do not add defensive code "just in case" unless the failure mode is real and documented.
- No backward-compatibility shims or legacy support.
- Prefer constants over new config objects unless the values differ across two or more prefabs/instances.
- Avoid GC-heavy runtime allocations, LINQ and closures in per-frame paths.
