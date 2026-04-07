# InspectorKit
[![Unity 6.0+](https://img.shields.io/badge/unity-6.0%2B-blue.svg)](https://unity3d.com/)
[![MIT License](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

InspectorKit is a Unity Editor extension that provides a collection of attributes for Unity Inspector.

## Features

- **Attribute-based inspector customization**
- **Group fields into boxes, foldouts, tabs, and horizontal layouts**
- **Conditional display of fields based on boolean values**
- **Inline editing of ScriptableObjects**
- **Info boxes for displaying messages**
- **Required field validation**
- **Button attributes for invoking methods**
- **Scope-based attribute application**

## System Requirements
Unity **6.0** or later is required. Make sure to include `using InspectorKit;` in your scripts.

## Installation

1. Open your Unity project
2. Import the InspectorKit package
3. The editor scripts will be automatically compiled


## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.


# Overview

### Button
Marks any **method** to appear as a clickable button in the inspector.

```csharp
public class ButtonTest : MonoBehaviour {

    public enum AttackMode { Melee, Ranged, Magic }
    [EnumToggleButtons]
    public AttackMode attackMode;

    [SerializeField] private int number = 1;
    [Button]
    private void Increase() { number++; }

    [Button]
    private void Decrease() { number--; }    
}
```
![button](docs/button_attribute.gif)

**Notes:**
- Works on `private`, `protected`, `public`, `static` methods
- Methods with parameters are shown but disabled (greyed out with a note)
- Supports Undo — changes are recorded before invocation
- Wrap with `#if UNITY_EDITOR` if the method should only exist in editor builds

### ReadOnly
Displays a field in the inspector but prevents editing.

```csharp
public class ReadOnlyTest : MonoBehaviour {

    [ReadOnly]
    [SerializeField] private float _currentHealth;

    // shown as tooltip
    [ReadOnly("Controlled by the animation system")]
    public Vector3 animatedPosition;

}
```
![readonly](docs/readonly_attribute.png)


### ShowIf / HideIf

Conditionally shows or hides a field based on another member's value.

```csharp
[SerializeField] private bool showIf1;
[SerializeField] private bool showIf2;

[ShowIf("showIf1")]
[SerializeField] private bool field1;
[ShowIf("showIf1")]
[SerializeField] private bool field2;

[ShowIf("showIf2")]
[SerializeField] private bool field3;
[ShowIf("showIf2")]
[SerializeField] private bool field4;
[LabelText("Show only if option == 2")]
public int option;
[ShowIf("option", 2)]   
public float option2;
```
![showif](docs/show_if_attribute.gif)

---

### MinMaxSlider

Renders a `Vector2` field as a dual-handle range slider. `.x` = min, `.y` = max.

```csharp
[MinMaxSlider(0f, 100f)]
public Vector2 healthRange = new Vector2(20f, 80f);

// Hide the numeric value fields for a cleaner look
[MinMaxSlider(0f, 1f, showValues: false)]
public Vector2 spawnProbability;
```
![minmaxslider](docs/min_max_slider.png)

> Field **must** be `Vector2`. Shows an error if another type is used.

---

### ProgressBar

Renders a `float` or `int` field as a coloured progress bar.

```csharp
// Static max
[ProgressBar("Health", 0f, 100f)]
public float health;

// Custom colour (r, g, b in 0–1 range)
[ProgressBar("Mana", 0f, 100f, r: 0.3f, g: 0.4f, b: 1f)]
public float mana;

// Dynamic max — reads from another field on the same component
[ProgressBar("Stamina", 0f, maxFieldName: "maxStamina")]
public float stamina;
public float maxStamina = 100f;
```
![progressbar](docs/progress_bar.png)

---

### Required

Draws a red error box below the field when an Object reference is `null`. Works at both edit-time and runtime.

```csharp
[Required]
public Transform target;

[Required]
[SerializeField] private Light lightSource;
```
![required](docs/required_attribute.png)

---

### FoldoutGroup

Groups consecutive fields under a collapsible foldout header. All fields sharing the same group name are collapsed together.

```csharp
[FoldoutGroup("Combat")]
public float damage = 10f;

[FoldoutGroup("Combat")]
public float attackSpeed = 1.5f;

[FoldoutGroup("Combat")]
public LayerMask hitLayers;

// Closed by default
[FoldoutGroup("Advanced Settings", defaultOpen: false)]
public float unusedExperimentalValue;
```
![foldoutgroup](docs/foldout_group.png)

**Rules:**
- Group names are case-sensitive
- Foldout state persists for the duration of the Unity session

For scope-based tab groups see [BeginFoldoutGroup / EndFoldoutGroup](#scope-attributes).

---

### BoxGroup

Groups fields inside a labelled box. All fields sharing the same group name are drawn in the same box.

```csharp
[BoxGroup("References")]
public AudioSource audioSource;

[BoxGroup("References")]
public Transform spawnPoint;

// Hide the label
[BoxGroup("_hidden_", showLabel: false)]
public float internalValue;

// Centered title (no left accent bar)
[BoxGroup("Combat Stats", centerTitle: true)]
public float damage;
```
![boxgroup](docs/box_group.png)

For scope-based tab groups see [BeginBoxGroup / EndBoxGroup](#scope-attributes).

---

### TabGroup

Groups fields into a tabbed interface. Fields sharing the same **GroupName** are collected; each unique **TabName** becomes one tab.

```csharp
// Per-field style (Odin-style)
[TabGroup("Settings", "Combat")]
public float damage = 10f;

[TabGroup("Settings", "Combat")]
public float range = 5f;

[TabGroup("Settings", "Movement")]
public float speed = 5f;

[TabGroup("Settings", "Movement")]
public float acceleration = 2f;
```
![tabgroup](docs/tab_group_attribute.gif)

**Notes:**
- All fields with the same `GroupName` must be declared consecutively
- The active tab is remembered for the duration of the Unity session
- Each tab gets its own box container with a blue-underlined tab bar

For scope-based tab groups see [BeginTabGroup / EndTabGroup](#scope-attributes).

---

### HorizontalGroup

Draws fields side-by-side in a horizontal row.

```csharp
[HorizontalGroup("Position")]
public float x;

[HorizontalGroup("Position")]
public float y;

[HorizontalGroup("Position")]
public float z;

// Fixed width for the first field
[HorizontalGroup("Size", width: 100f)]
public float width;

[HorizontalGroup("Size")]
public float height;
```
![horizontalgroup](docs/horizontal_group.png)

**Rules:**
- Fields must be declared consecutively
- Group names are case-sensitive
- The active group is remembered for the duration of the Unity session

For scope-based tab groups see [BeginHorizontalGroup / EndHorizontalGroup](#scope-attributes).

---

### InfoBox

Draws a message box (Info / Warning / Error) **above** the field in the inspector.

```csharp
// Info (default)
[InfoBox("This affects all instances globally.")]
public float globalMultiplier;

// Warning
[InfoBox("Performance-heavy on mobile.", InfoBoxType.Warning)]
public float shadowDistance;

// Error
[InfoBox("Do NOT change after first release!", InfoBoxType.Error)]
public string saveKey;

// Conditional — only show when another member is true
[InfoBox("Stamina disabled — value is ignored.", InfoBoxType.Warning, "!enableStamina")]
public float staminaValue;
```

> Multiple `[InfoBox]` attributes can be stacked on the same field (unlike most attributes).

![infobox](docs/info_box_attribute.png)

---

### Title

Draws a bold header **above** the field. Useful for separating inspector sections without grouping.

```csharp
[Title("Combat Configuration")]
public float damage;

// With subtitle and separator line
[Title("Audio Settings", "Adjust carefully — values are not validated", line: true)]
public AudioClip clip;
```

![title](docs/title_attribute.png)

---

### Suffix / Prefix

Appends or prepends a unit label to the field in the inspector without affecting the value.

```csharp
[Suffix("m/s")]
public float moveSpeed = 5f;        // shows: [  5  ] m/s

[Suffix("kg")]
public float mass = 80f;

[Suffix("°")]
public float turnAngle = 45f;

[Prefix("$")]
public float cost = 9.99f;          // shows: $ [  9.99  ]
```

![prefixsuffix](docs/prefix_suffix_attribute.png)

---

### TagPicker

Replaces a `string` field with a Unity tag dropdown.

```csharp
[TagPicker]
public string enemyTag = "Enemy";

[TagPicker]
[SerializeField] private string _groundTag;
```

> Field **must** be `string`. Shows an error if another type is used.

![tagpicker](docs/tag_attribute.png)

---

### ScenePicker

Replaces a `string` field with a dropdown of scenes listed in **File → Build Settings**.

```csharp
[ScenePicker]
public string nextScene;

[ScenePicker]
[SerializeField] private string _mainMenuScene;
```

> Only scenes added to Build Settings appear. A warning is shown if the current value is not in the list.

![scene](docs/scene_picker_attribute.png)

---

### LabelText

Overrides the display label of a field without renaming the C# member.

```csharp
[LabelText("Maximum Health Points")]
public float maxHealth;

[LabelText("Follow Target")]
public Transform target;
```

![labeltext](docs/label_attribute
.png)

---

### InlineEditor

Embeds the full inspector of a referenced `UnityEngine.Object` asset directly below the field. Useful for ScriptableObjects that are frequently tweaked.

```csharp
[InlineEditor]
public FlashlightSettings settings;       // expands open by default

[InlineEditor(expandByDefault: false)]
public EnemySettings enemyConfig;         // collapsed by default
```

![inlineeditor](docs/inline_editor.png)

**Notes:**
- Editors are cached per instance ID to avoid recreating them on every repaint
- Works on any `UnityEngine.Object` reference (ScriptableObjects, Materials, etc.)
- Changes made in the inline editor are immediately applied and marked dirty

---

### AssetPreview

Draws a thumbnail preview image below an `Object` reference field.

```csharp
[AssetPreview]
public Sprite icon;

[AssetPreview(64)]  // custom size in pixels (default: 48)
public Texture2D thumbnail;
```

![assetpreview](docs/asset_preview_attribute.png)

---

### GUIColor

Tints a single field's row with a custom colour **without** affecting other fields.

```csharp
[GUIColor(1f, 0.4f, 0.4f)]   // red tint — danger field
public float selfDestructDelay;

[GUIColor(0.4f, 1f, 0.4f)]   // green tint — safe value
public float healAmount;
```

![guicolor](docs/gui_color.png)

> For tinting a range of fields use the scope-based [BeginGUIColor / EndGUIColor](#scope-attributes).

---

### Dropdown

Provides a popup dropdown whose options come from a method or property returning an `IEnumerable`.

```csharp
[Dropdown("GetWeaponNames")]
public string selectedWeapon;

private IEnumerable<string> GetWeaponNames() =>
    new[] { "Sword", "Bow", "Staff" };

// Works with int indices too
[Dropdown("GetDifficultyLevels")]
public int difficulty;

private IEnumerable<string> GetDifficultyLevels() =>
    new[] { "Easy", "Normal", "Hard", "Nightmare" };
```

![dropdown](docs/drop_down.gif)

---

### OnValueChanged

Invokes a callback method whenever the field value changes in the inspector.

```csharp
[OnValueChanged("OnVolumeChanged")]
public float volume = 1f;

private void OnVolumeChanged() {
    AudioSource.volume = volume;
}
```

![onvaluechanged](docs/on_value_changed.png)

> The callback receives no parameters and must be a parameterless instance method.

---

### ValidateInput

Runs a validation function on the field value each repaint. Shows a red error if it returns `false`.

```csharp
[ValidateInput("IsPositive", "Value must be greater than zero.")]
public float spawnRadius;

private bool IsPositive(float value) => value > 0f;
```

![validateinput](docs/validate_input_attribute.gif)

---

### PropertyOrder

Overrides the visual display order of a field without changing its declaration position.

```csharp
[PropertyOrder(-10)]   // appears before fields with order 0 (default)
public string id;

[PropertyOrder(100)]   // pushed to the bottom
public bool debugMode;
```

![propertyorder](docs/property_order.png)

---

### Searchable

Adds an in-inspector search/filter UI to a collection (List or array of strings).

```csharp
[Searchable]
public List<string> tags;
```

![searchable](docs/searchable_attribute.gif)

---

## Scope Attributes

Scope attributes let you apply a behaviour to a **range** of fields using Begin/End markers, instead of decorating every field individually.

All scope attributes follow the same pattern:
- `[BeginXxx]` on the first field of the range — this field IS affected
- `[EndXxx]` on the first field OUTSIDE the range — this field is NOT affected

> If the scope continues until the end of the class, you can omit the `[EndXxx]` attribute completely. In C#, attributes must be attached to a member; placing an `[EndXxx]` attribute at the very bottom of a class without a member beneath it will cause an `Invalid token '}' in a member declaration` compiler error. **InspectorKit** automatically closes any open scopes at the end of the inspector list.

---

### BeginBoxGroup / EndBoxGroup

```csharp
[BeginBoxGroup("BoxGroup A")]
public float A;
public float B;
public float C;
[EndBoxGroup]

// Does not require [EndBoxGroup] 
[BeginBoxGroup("BoxGroup B")]
public float D;
public float E;
public float F;
```

![beginboxgroup](docs/begin_box_group.png)

---

### BeginFoldoutGroup / EndFoldoutGroup

```csharp
[BeginFoldoutGroup("Audio")]
public AudioClip clip;
public float volume;
[EndFoldoutGroup]
public float outsideField;

// Collapsed by default
[BeginFoldoutGroup("Advanced", defaultOpen: false)]
public float debugValue;
[EndFoldoutGroup]
```

---

### BeginHorizontalGroup / EndHorizontalGroup

```csharp
[BeginHorizontalGroup]
public float minDamage;
public float maxDamage;
public float critMultiplier;
[EndHorizontalGroup]
public float normalField;
```

---

### BeginTabGroup / Tab / EndTabGroup

Scope-style alternative to `[TabGroup]`. Use `[Tab("name")]` to switch tabs within the scope. Fields after each `[Tab]` marker (until the next `[Tab]` or `[EndTabGroup]`) belong to that tab.

```csharp
[BeginTabGroup("Settings")]
[Tab("Combat")]
public float damage;
public float range;
[Tab("Movement")]
public float speed;
public float acceleration;
[Tab("Audio")]
public AudioClip hitSound;
public float volume;
[EndTabGroup]
public float outsideField;   // ← drawn outside the tab group
```

![begin_tab_group](docs/begin_tab_attribute.gif)

**Notes:**
- `[BeginTabGroup]` takes the group key name
- Each `[Tab("name")]` starts a new tab; its fields follow until the next marker
- `[EndTabGroup]` ends the scope — that field draws normally outside the tabs
- Tab state persists for the duration of the Unity session

---

### BeginShowIf / EndShowIf

```csharp
[BeginShowIf("isDebugMode")]
public bool showGizmos;
public Color gizmoColor;
public float debugRange;
[EndShowIf]
public float alwaysVisible;
```

Supports the same condition syntax as `[ShowIf]`: fields, properties, methods, `!` negation, enum comparisons.

---

### BeginHideIf / EndHideIf

```csharp
[BeginHideIf("isSimplified")]
public float advancedOption1;
public float advancedOption2;
[EndHideIf]
public float alwaysVisible;
```

---

### BeginReadOnly / EndReadOnly

```csharp
[BeginReadOnly]
public float computedVelocity;
public string generatedId;
[EndReadOnly]
public float editableField;
```

---

### BeginGUIColor / EndGUIColor

```csharp
[BeginGUIColor(1f, 0.5f, 0.5f)]   // red tint for all danger fields
public float dangerValue1;
public float dangerValue2;
[EndGUIColor]
public float normalField;
```

---

### BeginDisabled / EndDisabled

```csharp
// Always disabled
[BeginDisabled]
public string readOnlyInfo;
[EndDisabled]

// Conditionally disabled
[BeginDisabled("isLocked")]
public float lockedValue;
[EndDisabled]
public float alwaysEditable;
```

---

## Combining Attributes

Multiple InspectorKit attributes can be stacked on the same field. The universal editor processes them in order:

```csharp
[BoxGroup("Behaviour")]
[ShowIf("isEnemy")]
[Required("An EnemySettings asset is required!")]
[InlineEditor]
[InfoBox("Tune combat values here.", InfoBoxType.Info)]
public EnemySettings enemySettings;
```

```csharp
[FoldoutGroup("Light")]
[ShowIf("enableFlicker")]
[Suffix("Hz")]
[InfoBox("High values may cause seizures on photosensitive players.", InfoBoxType.Warning)]
public float flickerSpeed = 8f;
```

### Editor Caching

- **Field list** is cached per `Type` — rebuilt only when the target type changes
- **Inline editors** are cached per `instanceID` — not recreated on every repaint
- **Foldout states** are stored in `Dictionary<string, bool>` on the editor instance — persist for the session

---

## Limitations

| Limitation | Reason |
|-----------|--------|
| Only one PropertyDrawer attribute per field | Unity engine restriction — stacking `[ReadOnly]` + `[Suffix]` on the same field won't work; use `[ReadOnly]` alone or write a combined drawer |
| `[ShowIf]` condition member must be on the same class | Cross-component conditions not supported |
| `[Button]` on methods with parameters shows disabled | Parameters can't be provided from inspector |
| `[InlineEditor]` height estimate may jump | Unity's layout system can't pre-calculate embedded inspector height |
| `[ScenePicker]` requires scenes in Build Settings | Scenes not added to Build Settings won't appear in the dropdown |
