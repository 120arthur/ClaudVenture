# Pull Request Review Checklist

This document contains common AI slop patterns that developers should watch out for. It defines critical checks that reviewers should validate for all pull requests.

## 1. Code Smells and Anti-Patterns

Principle: Deterministic outcomes, fast-fail on errors, fix upstream.

---

### 1.1 Null Checks Are Forbidden (99% of the time)

**CRITICAL**: Null checks should NOT exist in the codebase 99% of the time. Assume that components, parameters, dependencies, and singletons will exist unless the developer explicitly explains why they can be null.

**Flag ANY null check** unless:
- The developer provides a clear explanation why the value can legitimately be null
- It's handling external/non-deterministic systems (network responses, file I/O, user input)
- It's a Unity-specific edge case that's well-documented (e.g., destroyed objects in OnDestroy)

**Common offenders to flag:**
- Null checks on MonoBehaviour components, singletons, or logger objects
- Null checks on parameters that should always be provided
- Defensive null checks added "just in case" by AI tools

BAD:
```csharp
if (teamController != null)
    teamController.MoveUnit(direction);

if (GameController.Instance != null)
    GameController.Instance.StartGame();

if (enemy != null)
    spawner.Add(enemy);
```

GOOD:
```csharp
teamController.MoveUnit(direction);
GameController.Instance.StartGame();
spawner.Add(enemy);
```

**Exception**: External systems or Unity lifecycle edge cases are acceptable IF documented:
```csharp
// External API may return null - documented exception
var response = await apiClient.GetData();
if (response != null)
    ProcessResponse(response);
```

**SerializeField / inspector references:** Do not scatter `if (field == null) return;` in gameplay or per-frame code for the same `SerializeField` (or a dependency you always expect). Resolve in `Awake` or a single `Init` called from `Awake` (e.g. assign in the Inspector, `GetComponent`, or `GetComponentInChildren` once). If something required is still missing, `Debug.LogError` and return — do **not** `throw`. After that, the rest of the class assumes the reference is valid.

- **MonoBehaviours:** `OnValidate` for editor wiring (e.g. auto-pick a child component) and rules Unity's attributes cannot express.
- **Any Inspector field:** prefer Unity attributes (`[Min]`, `[Range]`, `[Tooltip]`) for ranges and hints. See `.claude/rules/code-standards.md` — section **Inspector validation**.

---

### 1.2 Null-Coalescing on Unity Objects

Unity's UnityEngine.Object overrides `==` but not the `?.` operator. Use explicit null checks when needed.

BAD:
```csharp
TimeUi?.UpdateTime();
```

GOOD:
```csharp
if (TimeUi != null)
    TimeUi.UpdateTime();
```

Applies to: MonoBehaviour, GameObject, ScriptableObject, Component. Does not apply to plain C# classes.

---

### 1.3 Try-Catch in Deterministic Game Systems

Do not use try-catch for in-game Unity systems. Errors must surface immediately.

BAD:
```csharp
try {
    enemy.TakeDamage(amount);
} catch (Exception e) {
    Debug.LogError(e);
}
```

GOOD:
```csharp
enemy.TakeDamage(amount);
```

Exception: Non-deterministic systems (networking, file I/O) may use try-catch.

---

### 1.4 Uncached GetComponent in Runtime Methods

Components used in runtime methods must be cached in fields.

BAD:
```csharp
public override bool IsControlled()
{
    var tunnelPiece = GetComponent<TunnelPiece>();
    return tunnelPiece != null && tunnelPiece.IsInTunnel;
}
```

GOOD:
```csharp
private TunnelPiece _tunnelPiece;

private void Start()
{
    _tunnelPiece = GetComponent<TunnelPiece>();
}

public override bool IsControlled()
{
    return _tunnelPiece.IsInTunnel;
}
```

---

### 1.5 Magic Strings

All string comparisons must use constants or enums.

BAD:
```csharp
if (state == "Idle") { }
animator.SetTrigger("Collect");
```

GOOD:
```csharp
private const string STATE_IDLE = "Idle";
if (state == STATE_IDLE) { }

private static readonly int CollectTrigger = Animator.StringToHash("Collect");
animator.SetTrigger(CollectTrigger);
```

---

### 1.6 Inline Flag Checks from External Classes

External class flag checks must be wrapped in methods.

BAD:
```csharp
if (otherClass.isActive && otherClass.currentState == 2 && !otherClass.isPaused)
    DoSomething();
```

GOOD:
```csharp
// In OtherClass:
public bool CanProcess() => isActive && currentState == 2 && !isPaused;

// Usage:
if (otherClass.CanProcess())
    DoSomething();
```

---

### 1.7 Garbage Collection Avoidance

GC spikes cause frame hitches. Avoid allocations in runtime code.

Patterns to avoid:
- Allocating Physics queries (use NonAlloc variants)
- String concatenation (use StringBuilder)
- LINQ in runtime code
- Lambdas/closures capturing variables
- Allocating new collections in methods

BAD:
```csharp
RaycastHit[] hits = Physics.RaycastAll(ray);
string s = "Score: " + score;
var enemy = enemies.Where(b => b.IsAlive).FirstOrDefault();
List<EnemyBase> GetNearby() => new List<EnemyBase>();
```

GOOD:
```csharp
private RaycastHit[] _hitBuffer = new RaycastHit[16];
private StringBuilder _sb = new StringBuilder(64);
private List<EnemyBase> _nearbyBuffer = new List<EnemyBase>();

int count = Physics.RaycastNonAlloc(ray, _hitBuffer);
_sb.Clear().Append("Score: ").Append(score);
for (int i = 0; i < enemies.Count; i++) if (enemies[i].IsAlive) return enemies[i];
void GetNearby(List<EnemyBase> results) { results.Clear(); /* populate */ }
```

---

### 1.8 Update Loop Overhead

Update loops run every frame. Minimize work by caching and event-driven updates.

Flag these patterns:
- Setting values every frame that rarely change
- Calculations that could run on state change instead
- Work that could be throttled or staggered

BAD:
```csharp
void Update()
{
    timeBar.maxValue = team.MaxTime; // unchanging
    scoreText.text = $"Score: {score}"; // string allocation
}
```

GOOD:
```csharp
void Start() { timeBar.maxValue = team.MaxTime; }
void OnScoreChanged() { scoreText.text = $"Score: {score}"; }
```

---

### 1.9 No Legacy / Backward Compatibility Support

**CRITICAL**: Do not add backward compatibility layers, legacy support, or deprecation shims. All changes should be breaking by default.

Flag these patterns:
- Obsolete attributes with compatibility wrappers
- Legacy code paths maintained "just in case"
- Version checks or feature flags for old behavior

BAD:
```csharp
[Obsolete("Use NewMethod instead")]
public void OldMethod() => NewMethod(defaultValue);
if (version < 2) LoadLegacyFormat();
public void DoThing() => DoThing(defaultOptions); // backward compatible overload
```

GOOD:
```csharp
public void NewMethod(int value) { }
LoadCurrentFormat();
```

**Exception**: External integrations (Steam API, third-party SDKs) may require version handling when dictated by the external system.

---

### 1.10 Spelling Mistakes in Identifiers

Flag typos in variable names, function names, class names, and other identifiers. ONLY flag at the **declaration site**, not at usage sites.

BAD:
```csharp
public class EnemyContoller // "Contoller" should be "Controller"
{
    private int helth; // "helth" should be "health"
    public void CalcuateScore() { } // "Calcuate" should be "Calculate"
}
```

---

### 1.11 Reflection Usage Across Assembly Boundaries

**CRITICAL**: Using reflection to cross assembly boundaries should be avoided. Prefer event-based approaches or bridge interfaces instead.

BAD:
```csharp
var method = component.GetType().GetMethod("HandleEvent");
method.Invoke(component, new object[] { eventData });
```

GOOD:
```csharp
[RemoteEvent]
public event Action<EventData> OnEventOccurred;
```

**Action**: If reflection is used, request documentation explaining why event-based approaches aren't feasible.

---

### 1.12 Prefer Constants Over Configuration

**CRITICAL**: Take an adversarial stance towards adding new components and config classes. If it's not configured differently in two or more prefabs/instances, it should be constants in code instead.

**Flag these patterns:**
- New components with the same configuration across all prefabs
- Config classes that only have a single instance
BAD:
```csharp
// Component with same values everywhere
public class ProximityDetector : MonoBehaviour
{
    [SerializeField] private float detectionRange = 5f;
}

// Config class only used once
[Serializable]
public class DetectionConfig
{
    public float detectionRange = 8f;
    public float checkFrequency = 1f;
    public float responseDelay = 0.5f;
    // ... only used in one place, same values everywhere
}
```

**GOOD:**
```csharp
// Constants in partial class
public partial class GhostEnemy
{
    private const float DETECTION_RANGE = 8f;
    private const float CHECK_FREQUENCY = 1f;
    private const float RESPONSE_DELAY = 0.5f;
    // ... logic here
}
```

**Exception - Acceptable When Multiple Instances:**
```csharp
// Config is appropriate when different instances need different values
[Serializable]
public class DetectionConfig
{
    public float detectionRange = 10f; // different per enemy type
    // ... used in multiple enemy prefabs with different values
}
```

**Action**: When a new config class is created, verify that it's used in multiple places with different values. If not, request that the developer refactor to use constants in code instead.

---

### 1.13 DRY Principle

Do not repeat yourself. Duplicated code increases maintenance burden and bug surface.

Flag these patterns:
- Repeated logic across methods or classes
- Copy-pasted code blocks with minor variations
- Hardcoded values repeated in multiple places

---

### 1.14 Leftover AI Implementation Comments

**CRITICAL**: Comments discussing specific implementation decisions or changes without proper context are forbidden. These are common in AI outputs and provide no value to future maintainers.

**Rationale**: Comments should explain "why" something works the way it does, not narrate "what" changed or parrot implementation details that are already obvious from the code itself.

**Flag these patterns:**
- Comments about breaking changes or updates
- Comments that reference previous implementations
- Comments that simply restate what the code does
- Comments discussing alternatives without explaining why the current approach was chosen

BAD:
```csharp
/// BREAKING CHANGE: Now returns IAsyncEnumerable for streaming support
public IAsyncEnumerable<string> ProcessData() { }

/// Updated to use a cache instead of a lookup
private void LoadConfig() { }

/// Changed from List to HashSet for better performance
private HashSet<int> _activeIds = new HashSet<int>();
```

GOOD:
```csharp
/// Streams results incrementally to avoid memory spikes with large datasets
public IAsyncEnumerable<string> ProcessData() { }

/// HashSet provides O(1) lookups - critical for frequent Contains() checks in Update()
private HashSet<int> _activeIds = new HashSet<int>();
```

**Action**: Request that implementation comments be removed or rewritten to explain architectural reasoning, performance requirements, or non-obvious behavior. If the code is self-explanatory, delete the comment entirely.

---
### 1.15 Direct MonoBehaviour Inheritance

**CRITICAL**: ALWAYS flag any class that directly inherits from `MonoBehaviour`. We want to minimize the number of components in the codebase.

**Rationale**: Every MonoBehaviour adds overhead to Unity's component system, increases prefab complexity, and makes the codebase harder to maintain. This is especially critical on the main character prefab, where we already have too many components.

**Flag with this message:**
---

### 1.16 Do Not Use `internal`

Do not use the `internal` access modifier in project code (`Assets/_Project`). Use `public` when another class needs the member; use `private` otherwise. `protected` remains acceptable for inheritance.

BAD:
```csharp
internal void BindQueen(PicnicQueenAnt queen)
internal Vector3 GetWorldPositionOnBitePerimeter(Vector3 antWorldPosition)
```

GOOD:
```csharp
public void BindQueen(PicnicQueenAnt queen)
public Vector3 GetWorldPositionOnBitePerimeter(Vector3 antWorldPosition)
```

See `.claude/rules/code-standards.md` — section **Style**.

---
