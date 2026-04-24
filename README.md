# BUNNY GARDEN 2 Cheat Mod

BepInEx + Harmony cheat mod for BUNNY GARDEN 2.

## Features

### Always-On (Harmony Patches)
| Patch | Effect |
|-------|--------|
| **SpendMoney** | Spending money **adds** it instead |
| **GetMoney** | Money always returns 9,999,999,999 |
| **IsDayOverByGamble** | Gambling never ends for the day |
| **IsCloseBar** | Bar never closes |
| **Initialize** | Starting money set to max |

### Hotkeys
| Key | Function |
|-----|----------|
| **F1** | Set money to 9,999,999,999 |
| **F2** | Max likability (all 6 characters) |
| **F3** | Free bar (reset charges + VIP available) |
| **F4** | Reset gambling count |
| **F5** | Unlock gallery / CG / ASMR |
| **F6** | Sober up (drunk = 0 for all) |
| **F7** | Unlock Steam achievements |
| **F9** | FULL UNLOCK (all at once) |
| **F10** | Toggle help overlay |

### Characters
Kana, Rin, Miuka, Erisa, Kuon, Luna

### Costumes
Uniform, Casual, SwimWear, Babydoll, Shirt, Bunnygirl, DLC01-DLC10

## Quick Setup

```powershell
cd "d:\SteamLibrary\steamapps\common\BUNNY GARDEN 2\ModTools"
.\setup_bepinex.ps1
```

## Manual Setup

1. Install [BepInEx 5.4.23.2 (x64)](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.2) to game root
2. Build: `dotnet build -c Release` in `ModTools\CheatMod\`
3. Copy `bin\Release\netstandard2.1\BunnyGarden2Cheat.dll` to `BepInEx\plugins\`
4. Launch game, press F10

## Technical Details

- **Engine:** Unity (Mono), Input System
- **Mod Loader:** BepInEx 5.4.x + Harmony 2.x
- **Target:** `GB.Game.GameData` (money, likability, bar, gambling, drunk)
- **Save:** `GB.Save.SaveData` (CG, ASMR, minigame unlocks)
- **Serialization:** MessagePack
