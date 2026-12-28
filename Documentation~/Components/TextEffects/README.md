# TextEffects

Animates a TextMeshPro text character by character, in UI (`TextMeshProUGUI`) and in 3D (`TextMeshPro`), with tags written in the text itself. It covers the appearance, the exit, pauses and continuous effects.

```text
<in fade dur=0.3 stagger=0.04><out drop dur=0.2 delay=2>Beware of the <wave freq=2 amp=0.1><rainbow speed=0.5>dragon</rainbow></wave>...<pause=0.5> run!
```

---

## Requirements

- Unity **6000.3** or later, with `com.unity.ugui` 2.0.0 or later (it includes TextMeshPro).

---

## Quick Start

1. Create the effects you need from **Create > Wealk's Playground > Text Effects**, and a **Library** that lists them. `Samples/Components/TextEffects/Effects` has one of each, ready to use.
2. Add `TextEffectAnimator` to the object with the text and assign the library.
3. Write the tags in the text and enter Play mode. Outside Play mode the text is shown clean, static and complete.

```csharp
animator.Shown += HandleShown;
text.text = "<in fade>Hello, <wave>world</wave>";
```

For a text created from code, add the component and assign `animator.Library`.

The [Samples](Documentation/Samples.md) have a scene with all the effects and another one with a real case.

---

## Tags

Times are in seconds, frequencies in Hz and distances in em, so a text looks the same in UI and in 3D. A parameter that is missing takes the default value of its asset.

| Tag | Parameters | Effect |
|---|---|---|
| `<wave>` | `freq`, `amp`, `phase` | Moves up and down. `phase` is the fraction of a cycle between two characters |
| `<shake>` | `freq`, `amp` | Trembles; `freq` is the changes of position per second |
| `<rainbow>` | `speed`, `spread`, `sat`, `val` | Cycles the hue. `spread` is the fraction of a cycle between two characters |
| `<pulse>` | `freq`, `min`, `max` | Oscillates between two scales |
| `<swing>` | `freq`, `angle`, `phase` | Tilts from side to side. `angle` is in degrees |
| `<in PRESET>` | `dur`, `stagger` | Appearance of the whole text |
| `<out PRESET>` | `dur`, `stagger`, `delay` | Exit of the whole text. Without `delay` it only leaves with `Hide()` |
| `<pause=SECONDS>` | | Delays the appearance of the characters after it |
| `<speed=MULTIPLIER>` | | Changes the pace of the characters after it, until the next `<speed>`: 2 is twice as fast |

- The presets are:
  - `fade` and `scale`.
  - `drop`, from the height `dist`.
  - `slide`, from the point `x`, `y` measured from the place of each character. When leaving, it goes to that point.
  - `slam`, from the scale `from`, with a `rebound` that is a fraction of the size. With `stagger=0`, its default, the whole text falls as one piece; with more, each character falls on its own.
- `<speed>` divides `stagger`. It does not change `dur`, the pauses or the exit. `<speed=1>` goes back to the normal pace.
- `dur=0` with a `stagger` is a typewriter. Without `<in>` or `<out>`, that transition is instantaneous.
- Effects can be nested and overlapped. Without a closing tag, they reach the end of the text.
- Tags the library does not know are left to TextMeshPro, and `<noparse>` is respected.
- A wrong value is ignored, and the Editor console says which one.

---

## API

| Member | Description |
|---|---|
| `Show()` | Plays the appearance. During an exit, each character comes back from its current progress |
| `Hide()` | Plays the exit. During an appearance, each character leaves from its current progress |
| `Skip()` | Completes the current transition, including its pauses |
| `Pause()`, `Resume()` | Freeze and resume everything |
| `PlaybackSpeed` | Multiplies the pace of the transitions, the pauses and the `delay`, for example while a button is held. The continuous effects keep their pace |
| `Library` | Effects that the text can use. Assigning a different one starts the text again |
| `State` | `Hidden`, `Appearing`, `Visible` or `Disappearing` |
| `Shown`, `Hidden` | Raised once for each completed transition |
| `TextEffectSettings.ReducedMotion` | For the whole game: stops `wave`, `shake`, `pulse` and `swing`, and turns `scale`, `drop`, `slide` and `slam` into a fade |

With **Play On Enable**, the appearance plays when the object is enabled and whenever the text changes. Without it, the text starts hidden until `Show()`, and a new text keeps the current state. Assigning the same text again does not restart it. **Use Unscaled Time** ignores the time scale, for example in pause menus.

---

## Creating an effect

An effect is a definition, which is the asset with the tag and its default values, and an `ICharEffect`, which changes one character. Nothing else has to be modified.

```csharp
using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Definitions;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;
using WealksPlayground.Components.TextEffects.Runtime.Structs;

[CreateAssetMenu(menuName = "Wealk's Playground/Text Effects/Hop", fileName = "HopEffect")]
public class HopEffectDefinition : TextEffectDefinition {
    [SerializeField]
    private float height = 0.2f;

    public override string Tag => "hop";
    public override string[] ParameterNames => new[] { "height" };
    public override bool IsMotion => true; // ReducedMotion stops it

    public override ICharEffect Create(TagParams parameters) {
        return new HopEffect(parameters.Get("height", height));
    }
}

public class HopEffect : ICharEffect {
    private readonly float height;

    public HopEffect(float height) {
        this.height = height;
    }

    public void Apply(ref CharState state, in CharContext context) {
        state.Offset.y += Mathf.Abs(Mathf.Sin(context.Time * 5f - context.Index)) * height * context.FontSize;
    }
}
```

1. Create its asset from the **Create** menu and add it to the library.
2. Use it: `<hop height=0.5>text</hop>`.

- `Create` only runs when the text changes or `ReducedMotion` does. `Apply` runs for every character and frame, so it must not allocate memory.
- Add to the state instead of replacing it: the previous effects have already changed it.
- Multiply distances by `context.FontSize`, which is the size of one em.
- `context.Position` is the place of the character measured from the center of the text. `slam` uses it to move all of them as one piece.
- For a new `in` and `out` preset, derive from `TextTransitionDefinition` and use `context.Progress`, which goes from 0 to 1 when entering and from 1 to 0 when leaving.

In the Editor, a change in a definition is applied at once to the texts on screen. If your definition needs `OnValidate`, override it and call the base method.

---

## Limitations

- Only `text` and `SetText(string)` read the tags. TextMeshPro does not call the preprocessor for the other `SetText` overloads (numeric arguments, `StringBuilder`, `char[]`) or for `SetCharArray`, so the tags would be drawn as text.
- `GetPreferredValues(string)` measures its argument with the tags included.
- The advanced text generator and the reverse geometry sorting are not supported, and the Editor console warns about it. The text stays static and complete, also after an exit. The events are still raised: `Shown` as soon as the text is on screen and `Hidden` after the exit.
- Underlines, strikethroughs and `<mark>` are not animated. They appear once the whole text is visible.
- Effects on characters inserted by a `<style>` of a style sheet may start or end in the wrong place.

---

## License

[MIT](../../../LICENSE.md)
