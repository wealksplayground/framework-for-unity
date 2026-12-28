# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

#### Components
- `TextEffectAnimator` — MonoBehaviour that animates the TextMeshPro text of its object character by character, in UI and in 3D. It has `Show()`, `Hide()`, `Skip()`, `Pause()` and `Resume()`, the `PlaybackSpeed`, `Library` and `State` properties, and the `Shown` and `Hidden` events.
- `TextEffectLibrary` — asset with the effects and the transitions that a text can use.
- `TextEffectSettings` (static) — `ReducedMotion` stops the effects that move the characters and turns the transitions that do into a fade, in the whole game.
- `TextEffectState` enum — stage of a text (`Hidden`, `Appearing`, `Visible`, `Disappearing`).

#### Tags
- `<wave>`, `<shake>`, `<rainbow>`, `<pulse>` and `<swing>` — continuous effects.
- `<in>` and `<out>` — appearance and exit of the whole text, with the presets `fade`, `scale`, `drop`, `slide` and `slam`.
- `<pause>` and `<speed>` — a wait and a change of pace in the middle of the text.

#### Custom effects
- `TextEffectDefinition` and `TextTransitionDefinition` — base assets of a new effect and of a new preset.
- `ICharEffect` — what an effect does to one character, with the `CharState` that it changes and the `CharContext` that it reads.
- `TagParams` — values written in a tag.

#### Parsing
- `TextEffectParser` — splits a text into the clean text and the effects, transitions, pauses and changes of pace of its tags, which it returns in a `TextEffectParseResult`.
- `TextEffectTagSet` — tags and presets that the parser recognizes.
