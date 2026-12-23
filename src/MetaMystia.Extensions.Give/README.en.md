# MetaMystia.Extensions.Give

[简体中文](README.md)

Adjust ingredient, beverage, and food quantities in the MetaMystia console.

## Requirements

- Game: a version compatible with the installed MetaMystia version
- BepInEx: 6 IL2CPP
- MetaMystia: `0.32.1` or newer

## Installation

Place `MetaMystia.Extensions.Give-v2.0.0.dll` in `BepInEx/plugins/`.

## Commands

```text
/give add [category] <name or ID> [count]   Add items; the default count is 1
/give set [category] <name or ID> <count>   Set the count; 0 clears the item
/give list <category>                       Browse items
```

Categories are `ingredient`, `beverage`, and `food`. Specify a category when using an ID; use double quotes for names containing spaces, and use a category and ID for names containing double quotes. If a name matches multiple items, the console lists the candidates.

Completion displays item names and inserts their categories and IDs. The list shows names and IDs. Use the left and right arrow keys to turn pages while the input field is empty. Typing or closing the console exits the list.

## Behavior

- The console displays the count before and after each change. Added items also use the game's normal acquisition notification.
- Counts above the game's storage limit are capped. Unlimited stock cannot be changed.
- In multiplayer, the command changes the current player's storage. Subsequent actions follow the normal game and MetaMystia behavior.

[Back to project home](../../README.en.md)
