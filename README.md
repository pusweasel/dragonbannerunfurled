# Dragon Banner Unfurled

Dragon Banner Unfurled is a single-player campaign mod for Mount & Blade II: Bannerlord 1.5.7. It lets you collect tassels for the assembled Dragon Banner, choose up to three, and apply their banner effects to the formation carrying the active Dragon Banner.

## Features

- Collect 11 tassels, each granting a different banner effect.
- Attach one to three owned tassels from a custom UI screen.
- Aura strengths use Bannerlord's banner effect values and scale with banner tier.
- Open the selection screen with a configurable key and modifier. The default is **Ctrl+B**.
- Optional War Sails integration changes how Istiana's and Arzagos's tassels are distributed. War Sails is not required.

## Requirements

- Mount & Blade II: Bannerlord **1.5.7**
- Native, SandBoxCore, Sandbox, and StoryMode
- Bannerlord.Harmony
- Mod Configuration Menu (MCM) v5, module `Bannerlord.MBOptionScreen`

Load Harmony and MCM before Dragon Banner Unfurled. War Sails is optional. This is a single-player module; it does not add multiplayer support and will not work in sandbox mode and the Dragon Banner does not exist in that mode.

## Tassels and effects

| Tassel | Effect |
| --- | --- |
| Standard | Increased damage against mounted troops |
| Istiana | Increased troop movement speed |
| Arzagos | Decreased shield damage taken |
| Vlandia | Increased charge damage |
| Battania | Increased ranged damage |
| Sturgia | Decreased ranged damage taken |
| Northern Empire | Decreased melee damage taken |
| Western Empire | Decreased morale shock |
| Southern Empire | Increased melee damage |
| Aserai | Reduced ranged accuracy penalties |
| Khuzait | Increased mount movement speed |

Selected tassels can be mixed and matched.

## Getting tassels

- **Standard:** Granted automatically while the assembled Dragon Banner is in the main party or equipped by the player.
- **Kingdom tassels:** Buy one from its kingdom's ruler while at peace, capture the ruler and exchange their freedom for it, or become that kingdom's ruler. Becoming ruler grants that kingdom's tassel automatically. If its kingdom is eliminated, ask Istiana or Arzagos to recover it.
- **Istiana and Arzagos:** Assemble the Dragon Banner and start the matching Create Kingdom story quest through that mentor. You do not have to found a kingdom.
- **War Sails installed:** When the first matching mentor quest starts, choose either Istiana's movement speed tassel or Arzagos's shield protection tassel. The unchosen tassel is held by the Nord ruler and can be recovered from them. If the Nord kingdom is eliminated, ask either mentor to recover the missing tassel the same as you would other Kingdom Tassels.
- **Tassel information:** Ask either mentor to describe tassels, identify their current holder, or explain the available ways to obtain them.

## Banner strength

The strength of the banner's powers is based on the number of eligible vassal clans in the player's kingdom. The player's own ruling clan is excluded. Clans below the configured minimum clan tier are not counted. If the player has no kingdom or is not its ruler, the banner uses Tier 1 banner strengths.

Default thresholds:

- **Tier 1:** Fewer than 6 eligible vassal clans
- **Tier 2:** At least 6 and fewer than 11 eligible vassal clans
- **Tier 3:** At least 11 eligible vassal clans

MCM can also disable automatic tier and use a fixed Tier 1, 2, or 3 override.

## MCM settings

### Tassel purchases

- Base price text field, default **10,000 denars**.
- Trade discount: reduces price by 0.2% per Trade skill level.
- Charm discount: reduces price by 0.2% per Charm skill level.
- Relation modifier: positive relation reduces price by 0.5% per point; negative relation increases it by the same rate.
- Enabled modifiers multiply together, preventing a combined discount from exceeding 100%.

The configured base price is also used for purchases from the Nord ruler.

### Banner strength

- Vassal clan thresholds for Tier 2 and Tier 3.
- Minimum clan tier for vassals to count.
- Automatic tier or fixed tier override.

### Shortcut and cheats

- Shortcut key and modifier dropdowns; defaults to **Ctrl+B**.
- **Give me all tassels** grants every tassel ownership flag for the current campaign.

## Building

The build script uses the default Bannerlord installation path configured for this project:

```powershell
.\build.ps1
```

To use another installation path:

```powershell
.\build.ps1 -BannerlordDir "D:\SteamLibrary\steamapps\common\Mount & Blade II Bannerlord"
```

The build compiles `Source\DragonBannerUnfurled.csproj` against the game's assemblies and outputs `bin\Win64_Shipping_Client\DragonBannerUnfurled.dll`.

## Installation

Copy the module folder into the game's `Modules` directory. It should contain:

```text
Modules/DragonBannerUnfurled/
├── SubModule.xml
├── GUI/Prefabs/DragonBannerUnfurledSelection.xml
└── bin/Win64_Shipping_Client/DragonBannerUnfurled.dll
```

Enable Harmony, MCM, and the required base game modules, then enable Dragon Banner Unfurled in the launcher. The project does not bundle Bannerlord, Harmony, or MCM assemblies.
