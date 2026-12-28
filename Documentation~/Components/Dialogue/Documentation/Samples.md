# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Components/Dialogue/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Components/Dialogue/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

The dialogues are in `Samples/Components/Dialogue/Dialogues/`, and the scenes copy them to `Assets/StreamingAssets/Dialogues/` and delete the copies when they close. [File Format](FileFormat.md) explains their contents.

---

## Overview

`DialogueOverview` loads `Tour.json`, which has free and localized lines, options, a `BoolBranch`, a `ConditionalBranch`, events when a line starts and ends and when an option is chosen, and a jump to `TourEnd.json`. The function that the conditions use returns the number of coins on the floor, so changing it changes the path of the conversation. A localized line appears as `[section.label]`, which is what the module gives to the game.

---

## Demo

A merchant that sells potions with `Merchant.json` and `Farewell.json`. `MerchantDialogue` derives from `DialogueComponent` and binds the `Gold` function and the `GiveItem` event in `RegisterBindings`. `ConversationPanel` shows any dialogue with a button for each option. Without enough gold, the conversation takes the other path. Click the merchant to talk.
