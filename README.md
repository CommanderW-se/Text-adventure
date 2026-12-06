# Text Adventure

![Main menu](docs/images/main-menu.png)

A small C# console adventure set in the forest of Safe Haven. Instead of simply defeating enemies, you tame creatures, turn them into friends, and build a camp that helps you grow stronger. Progress by earning XP and money, meeting new creatures, and improving your companions' healing abilities through permanent camp upgrades.

**Status:** Early development / playable prototype.

## Features

- Turn-based encounters using actions such as petting, hugging and throwing a ball.
- Creature taming and companion-based healing.
- Player levels, XP, money and difficulty settings.
- Camp resting and a building upgrade system with persistent healing bonuses for existing and newly tamed companions.
- JSON character saving from the camp menu; loading is implemented but still needs a fix before it can resume gameplay.
- Range-checked numeric input for the main menu, equipment selection, actions, camp and building menus.
- JSON-driven content: 100 enemies across 20 levels and 40 healing buildings covering five creature types.

## Screenshots

### Encounter and equipment selection

![Encounter and equipment menu](docs/images/encounter.png)

### Taming and companion healing

![Successful taming and healing](docs/images/taming.png)

These screenshots show an earlier development build.

## Getting started

Open `Text adventure.slnx` in Visual Studio, restore the Newtonsoft.Json NuGet package, and build the project targeting .NET Framework 4.8. The game expects `enemys.json` and `buildings.json` in its working directory; the current data files are tracked under `Text adventure/bin/Debug/`.

## Development log

### Devlog 1 — Core gameplay and content expansion (2026-12-05)

- Implemented the initial encounter, equipment, taming, healing and progression systems.
- Added camp and building mechanics, including purchases and creature-specific healing upgrades.
- Corrected building selection indexes, purchase deduction order and building-list initialization.
- Expanded the JSON content to 100 enemies and 40 buildings with AI assistance.

### Devlog 2 — Permanent upgrades, saving and stability (2026-12-06)

- Added `AddFriend()` so newly tamed companions receive the healing bonuses of previously constructed buildings that match their creature type.
- Added effect dispatch using `Building.Type` when constructing buildings and recruiting friends. Healing is currently the only implemented effect.
- Added a Save option to the camp menu that serializes the character, friends, equipment, buildings and progression to `save.json` using Newtonsoft.Json.
- Added a Load option to the main menu that reads the saved character. Resuming the game from a save still needs a fix.
- Fixed the encounter-list clearing bug that caused the enemy pool to become empty after the first battle.
- Added `GetNumber()` with `int.TryParse()` and range validation to reduce crashes caused by invalid menu input.

### Saving and loading

At camp, select **3) Save** to create or overwrite `save.json` in the game's working directory. The file stores the current character and its associated data. Difficulty is not currently saved.

The main menu contains **2) Load**, but in the current version the success flag is not set after deserialization, so loading does not yet resume the adventure.

### Next steps

- Fix the load-game success flag and test save/load round trips.
- Add more building effects beyond healing.
- Create independent enemy instances for each encounter so previous battles do not affect enemy starting HP.
- Improve building purchase validation, including unavailable choices and purchases without eligible companions.
- Extend numeric input validation to the difficulty selection menu.
- Continue gameplay balancing and testing.

## Note on AI-assisted documentation

This README and its development logs are AI-generated with my guidance because I have dysgraphia. I use AI-assisted writing to make my project documentation clearer and easier to read. The expanded enemy and building JSON data was also generated with AI assistance.
