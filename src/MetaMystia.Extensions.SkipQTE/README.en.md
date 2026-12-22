# MetaMystia.Extensions.SkipQTE

[简体中文](README.md)

Skip the cooking rhythm game during service and maintain the instant evaluation, patience freeze, and throw delivery buffs.

## Requirements

- Game: `RELEASE 4.4.0e`
- BepInEx: 6 IL2CPP
- MetaMystia: `0.31.3` or newer

## Installation

Place `MetaMystia.Extensions.SkipQTE-v1.1.0.dll` in `BepInEx/plugins/`.

## Commands

```text
/skipqte       Toggle the module
/skipqte on    Enable the module
/skipqte off   Disable the module
```

The setting is saved automatically and persists across restarts.

## Behavior

- Cooking rhythm games are treated as successful immediately; the game and MetaMystia handle rewards and cooking as usual.
- The three buffs remain active during service. If the game temporarily blocks new buffs, they resume when the restriction ends.
- The module is disabled with a notice when the game version is unsupported.
- Cooking rhythm games are still skipped while connecting to or connected to multiplayer, but continuous buffs are disabled until disconnecting. A notice appears in the console.

[Back to the project](../../README.en.md)
