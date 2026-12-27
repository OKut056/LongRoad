# LongRoad · 长路

[简体中文](README.md) · English

LongRoad lets you and your clan keep leveling past 62 in *Mount & Blade II: Bannerlord* singleplayer. It preserves the original XP thresholds through level 62 and applies multipliers only to newly earned character XP. Other clans keep their usual progression.

[Download LongRoad 1.3.0](https://github.com/OKut056/LongRoad/releases/download/v1.3.0/LongRoad-1.3.0.zip) · [Latest release](https://github.com/OKut056/LongRoad/releases/latest)

Choose `LongRoad-<version>.zip` under **Assets**. The automatic source archives omit the compiled mod.

## Installation

1. Install and enable Bannerlord.Harmony. Mod Configuration Menu (MCM) v5 is optional. The build uses Bannerlord v1.3.15, Harmony 2.4.2 and MCM 5.12.2.
2. Back up your settings and move any older LongRoad installation out of Modules. Extract the archive so the game can find `Modules/LongRoad/SubModule.xml`.
3. Enable LongRoad in the launcher after the official modules and its active dependencies. Disable other mods that replace the leveling system, including CustomCharacterDevelopmentModel.
4. Try a copy of a normal save first. Save under a new name and reload it before continuing.

## Configuration

With MCM enabled, open **Mod Options → 长路 · 家族成长**. The in-game interface is in Chinese. When MCM settings are unavailable, LongRoad reads [multipliers.txt](module/multipliers.txt) from the installed LongRoad folder. Restart the game after editing the file. Each configuration keeps its own values.

Run `longroad.status 45` in the console to check the active settings source and both multipliers at level 45. `Defaults` means the file could not be read or parsed.

| Hero level | Player | Other members of your clan |
| --- | ---: | ---: |
| 1–39 | 1× | 1.5× |
| 40–44 | 2× | 3× |
| 45–49 | 4× | 6× |
| 50–54 | 10× | 15× |
| 55–59 | 25× | 37.5× |
| 60–61 | 60× | 90× |
| 62+ | 80× | 120× |

Each hero uses their own level. Recruited companions and heroes who marry into your clan receive the extra family multiplier, which defaults to 1.5×. The bonus ends when they leave. Skill XP, level rewards and perk rules stay unchanged.

From level 62 onward, each level costs 405,599,173 XP before multipliers. The progress bar reuses a 10-million-unit scale to keep the stored value within the game's integer range. Keep the mod enabled after passing 62. Reloading can discard less than one display unit of fractional progress. LongRoad does not undo level jumps from other mods or handle large XP surpluses accumulated at the original cap.

## Refund clan members’ points

Back up your save and turn off automatic clan perk allocation. Pause on the campaign map and close the character screen. In MCM, choose a member, preview the refund and confirm. Alternatively, run these console commands in order, replacing ID with the member's listed identifier.

```text
longroad.list
longroad.refund ID
longroad.refund ID confirm
```

Only other living adult members of your clan qualify. The refund returns all focus points and every attribute point above 2 per attribute, including points from character creation. The hero keeps their level, XP, skill levels and perks. Confirmation takes effect immediately, even if you later cancel the MCM settings screen.

## Build and tests

Run `./build.ps1 -Game 'C:\path\to\Bannerlord'` in Windows PowerShell. Building requires the game, Harmony, MCM v5 and the .NET Framework 4.x compiler. MCM is optional at runtime. The archive in `dist` excludes third-party assemblies.

Offline tests simulate leveling, clan membership changes and refunds. They also check startup without MCM and configuration switching with real MCM types and a simulated settings provider. In-game menus, save compatibility and interactions with other mods still need playtesting.

## Contributors

- [OKut056](https://github.com/OKut056) · Project maintenance, gameplay design and balance
- OpenAI Codex · Development, offline testing and documentation assistance
