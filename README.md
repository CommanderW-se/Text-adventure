# Text Adventure

![Main menu](docs/images/main-menu.png)

A small C# console adventure set in the forest of Safe Haven. Instead of simply defeating enemies, you tame creatures, turn them into friends, and build a camp that helps you grow stronger. Progress by earning XP and money, meeting new creatures, and improving your companions' healing abilities.

**Status:** Early development / playable prototype.

## Features

- Turn-based encounters using actions such as petting, hugging and throwing a ball.
- Creature taming and companion-based healing.
- Player levels, XP, money and difficulty settings.
- Camp resting and a building upgrade system.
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

### Next steps

- Apply existing building bonuses to newly tamed friends, not only existing companions.
- Use `Building.Type` to support effects beyond healing.
- Improve encounter handling, purchase validation and game balancing.
- Complete save/load functionality.

## Note on AI-assisted documentation

This README and its development logs are AI-generated with my guidance because I have dysgraphia. I use AI-assisted writing to make my project documentation clearer and easier to read. The expanded enemy and building JSON data was also generated with AI assistance.
