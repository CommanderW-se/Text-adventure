# Text Adventure

![Main menu](docs/images/main-menu.png)

**A creature-taming console adventure written in C# and set in the forest of Safe Haven.**

You wake up in an unfamiliar forest after being rescued by a stranger. Rather than defeating creatures outright, your goal is to tame them, turn them into friends, and build a camp that helps you survive increasingly difficult encounters.

**Development status:** Early development / alpha prototype.

## Features

- Turn-based encounters with randomly selected creatures appropriate to your level.
- Equipment actions such as petting, hugging, tickling and throwing a ball.
- Creature taming and companion-based healing.
- Character progression through XP, levels and money.
- Camp activities: sleeping, constructing buildings and saving the game.
- Permanent, creature-specific building bonuses that also apply to newly tamed friends.
- Three difficulty settings: Easy, Normal and Hard.
- Local JSON-based character saving and loading.
- Numeric input validation for most menus.
- Data-driven content with **100 creatures, 20 creature levels and 40 buildings**.

## Screenshots

### Equipment selection

![Encounter and equipment menu](docs/images/encounter.png)

### Taming and companion healing

![Successful taming and healing](docs/images/taming.png)

The screenshots show an earlier development build; some text and balancing values have changed.

## Getting started

### Requirements

- Windows with .NET Framework 4.8 (or a compatible later 4.x runtime).
- For development: Visual Studio with .NET desktop development tools, the .NET Framework 4.8 targeting pack and support for `.slnx` solutions.
- Newtonsoft.Json 13.0.4, restored through NuGet when building from source.

### Playing a packaged build

1. Download a Windows build from [Releases](https://github.com/CommanderW-se/Text-adventure/releases), if available.
2. Extract the entire archive into a folder.
3. Keep the executable, configuration file, Newtonsoft.Json DLL and both game-data JSON files together.
4. Launch `Text adventure.exe` from that folder.

### Building from source

1. Clone the repository.
2. Open `Text adventure.slnx` in Visual Studio.
3. Restore NuGet packages.
4. Build the solution using Debug or Release configuration.
5. Ensure `enemys.json` and `buildings.json` are in the executable's working directory before starting the game.

The JSON files are currently tracked in `Text adventure/bin/Debug/` and are listed as solution items. They are not automatically copied by the project file into the Release output, so copy them manually if building in Release mode.

## How to play

Start a new adventure from the main menu and enter your character's name. You begin at level 1 with 10 HP, 10 money and a coziness value of 1.

### Encounters

Choose an item and then one of its actions. The selected action's base strength is multiplied by your character level.

| Equipment | Actions and current base strengths |
| --- | --- |
| Hand (two identical slots) | Pet: 2, Hug: 3, Tickle: 4 |
| Ball | Throw: 5, Put down: 3, Roll: 2 |

When a creature's HP reaches zero or below, it becomes your friend. If it is not tamed yet, it damages your character. Encounters draw from creatures whose level is less than or equal to yours.

### Progression and healing

| Mechanic | Current calculation |
| --- | --- |
| Action strength | Base strength × player level |
| XP reward | Creature level × creature damage × coziness, rounded to an integer |
| Money reward | Creature level × 2 |
| Level-up threshold | Player level × 10 XP |
| Incoming damage | Creature damage + difficulty value |
| Healing per friend | Friend healing × coziness ÷ difficulty value, rounded to an integer |

Tamed creatures start with a healing value equal to their original damage. Your friends heal you after surviving encounters. Leveling up resets XP to zero; excess XP is not carried forward.

### Camp and buildings

Camp is offered when your XP is zero, normally after leveling up. Choose Sleep, Build or Save.

Sleeping increases coziness by 0.1 and triggers companion healing. Building purchases use money and improve the healing of matching creature types. Successfully constructed buildings are stored on your character, and future friends inherit applicable bonuses through `AddFriend()`.

The building effect is selected using `Building.Type`; currently, only `healing` is implemented.

### Difficulty

| Difficulty | Internal value |
| --- | ---: |
| Easy | 1 |
| Normal (default) | 3 |
| Hard | 6 |

Higher difficulty increases incoming damage and reduces healing. Sound and light settings are listed in the menu but have not yet been implemented.

## Game content

The two JSON databases contain five creature categories: beast, spirit, construct, elemental and dragon. Each creature level has five entries, and there are eight building tiers per category.

| Data file | Entries | Purpose |
| --- | ---: | --- |
| `enemys.json` | 100 | Creature names, HP, levels, types and damage |
| `buildings.json` | 40 | Building names, prices, effects, target creature types and bonus amounts |

### Example creature

```json
{
  "name": "Wolf Pup",
  "hp": 8,
  "level": 1,
  "type": "beast",
  "damage": 2
}
```

### Example building

```json
{
  "name": "Straw Nest",
  "cost": 5,
  "type": "healing",
  "forType": "beast",
  "incrument": 1
}
```

The existing field names, including `incrument`, are retained for compatibility with the game's C# classes. The data files can be edited to expand the game without changing the source code, provided their structure remains compatible.

## Saving and loading

At camp, choose **3) Save** to write your character to `save.json`. This includes HP, coziness, XP, level, money, equipment, friends and constructed buildings.

Choose **2) Load** from the main menu to resume a saved character. The load success flag was corrected in the latest development changes.

The game currently uses one local save file, overwrites it when saving, and does not persist difficulty settings. Save/load round-trip behavior has not been independently playtested for this README.

## Technical overview

- **Language:** C#
- **Application type:** Console application
- **Target framework:** .NET Framework 4.8
- **JSON library:** Newtonsoft.Json 13.0.4
- **Architecture:** Object-oriented game models and console-based game logic in `Program.cs`.

| Class | Responsibility |
| --- | --- |
| `Caracter` | Player stats, equipment, progression, friends and building upgrades |
| `Enemy` | Creature attributes and taming condition |
| `Friend` | Tamed creature information and healing |
| `Building` | Purchase cost, target creature type and effect |
| `Equpment` | Available actions and their base strengths |
| `Program` | Menus, encounter loop, camp, settings and JSON persistence |

Class names are shown exactly as they appear in the source.

### Repository structure

```text
Text-adventure/
├── Text adventure.slnx
├── Text adventure/
│   ├── Program.cs
│   ├── Text adventure.csproj
│   ├── App.config
│   ├── packages.config
│   ├── Properties/
│   │   └── AssemblyInfo.cs
│   └── bin/Debug/
│       ├── enemys.json
│       └── buildings.json
├── docs/images/
│   ├── main-menu.png
│   ├── encounter.png
│   └── taming.png
└── README.md
```

## Development log

### Devlog 1 — Core gameplay and content expansion (November 1 – December 5, 2026)

- November 1–3: Created the project, main menu and basic character creation.
- November 8–11: Developed and simplified the equipment action system.
- November 16: Introduced taming, the friend class and leveling.
- November 19: Implemented camp mechanics.
- November 25: Added buildings and expanded gameplay systems.
- December 5: Introduced money and improved building loading, selection, purchase handling and console presentation.
- Expanded the JSON content to 100 enemies and 40 buildings with AI assistance.
- Added the original README documentation and gameplay screenshots.

### Devlog 2 — Permanent upgrades, saving and stability (December 6, 2026)

- Implemented `AddFriend()` so newly tamed friends inherit applicable building bonuses.
- Added building-effect selection through `Building.Type`, currently supporting healing.
- Introduced JSON-based saving and loading of the player character.
- Removed the enemy-list clearing bug that caused subsequent encounters to fail.
- Introduced range-checked input through `GetNumber()` and `int.TryParse()`.
- Fixed the load-game success flag so the load branch can resume gameplay.
- Adjusted the ball's throw strength from 10 to 5 for testing and balancing.

Relevant commits: [permanent upgrades and persistence](https://github.com/CommanderW-se/Text-adventure/commit/7bdcebb1016866ef8229338174bde60f8202363f), [battle fixes](https://github.com/CommanderW-se/Text-adventure/commit/a8a9f5ae40b7d6a507d3d08969f7ac1aa8c92c60), [input validation](https://github.com/CommanderW-se/Text-adventure/commit/2eb7f4392cf0fadab0913b0777f98a29648745d6), [loading fix](https://github.com/CommanderW-se/Text-adventure/commit/d4a6e81341e26eaede448830362575f879d33c36), [testing value adjustment](https://github.com/CommanderW-se/Text-adventure/commit/4519bc65e77cb9a658305d946df5c7f3925d97a1).

## Known issues and planned improvements

- Create independent enemy instances per encounter. The current battle code modifies objects from the shared enemy database, so HP can remain depleted across encounters.
- Improve building purchase validation: unavailable menu choices can cause index errors, and money can be deducted when no eligible companion exists.
- Add more building effects beyond healing.
- Validate numeric input in the difficulty selection menu.
- Implement the unfinished sound and light settings.
- Verify save/load round trips and consider saving difficulty alongside the player.
- Improve healing feedback to display the actual difficulty-adjusted healing amount.
- Refine progression, HP, encounter balance and error handling.

## AI assistance and accessibility

This README and its development logs are AI-generated with my guidance because I have dysgraphia. I use AI-assisted writing to make my project documentation clearer and easier to read.

AI has also assisted with generating the expanded enemy and building JSON databases, troubleshooting and development suggestions.

## Author

[CommanderW-se](https://github.com/CommanderW-se)

---

*This documentation reflects the repository as reviewed on December 6, 2026. Features and balance may change as development continues.*
