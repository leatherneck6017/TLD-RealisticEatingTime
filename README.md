# Realistic Eating Time

[![Total Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-RealisticEatingTime/total.svg?label=total%20downloads)](https://github.com/leatherneck6017/TLD-RealisticEatingTime/releases)
[![Latest Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-RealisticEatingTime/latest/total.svg?label=latest%20downloads)](https://github.com/leatherneck6017/TLD-RealisticEatingTime/releases/latest)

<img width="960" height="540" alt="Realistic Eating Time" src="imgs/RealisticEatingTime-thumbnail.jpg" />

In vanilla you can put away a kilogram of moose meat in under a minute. Realistic Eating Time makes the time it takes to eat and drink follow how much you're actually putting away. A light snack is still quick, but a whole steak takes a while.

## Features

- Eating time scales with the weight of the food. By default it's 90 game seconds per 0.1 kg, so a 1 kg roast takes 15 game minutes.
- Drinking time scales with the amount you drink, by default 12 game seconds per 0.1 L. That covers water from a bottle, and drinks like tea, coffee and soda.
- It uses what you're really about to eat or drink. If you're nearly full or your thirst is almost quenched, you only get the time for the part you'll finish, not the whole item.
- A stack counts as one item, since you only eat one at a time.
- Canceling halfway still works like it always did: you get what you ate so far.
- A meal is never quicker than vanilla. Light food just takes its normal vanilla time.
- Time shows up in real seconds on the progress bar. The mod works out how many that is from your day length, so it's right for custom day lengths too.
- Writes a line to the MelonLoader log when a meal or drink starts, with the item, the weight or liters, and the old and new times.
- Writes another line when it ends, whether you finished or canceled, with the calories you actually got out of what was planned, and the liters for drinks and water. For example: `Steak: canceled, 412 of 825 cal (50%)`.

## Settings

Open OPTIONS > MOD SETTINGS > REALISTIC EATING TIME. Settings are saved in `Mods/RealisticEatingTime/RealisticEatingTime.json`.

- ENABLE EATING TIME (default on): scales the time it takes to eat food.
- GAME SECONDS PER 0.1 KG (default 90): how long 0.1 kg of food takes. From 0 to 300. At 0 food takes its vanilla time.
- ENABLE DRINKING TIME (default on): scales the time it takes to drink.
- GAME SECONDS PER 0.1 L (default 12): how long 0.1 liters takes. From 0 to 120. At 0 drinks take their vanilla time.
- MINIMUM TIME (default 3 S): nothing takes less than this many real seconds. From 1 to 30.
- MAXIMUM TIME (default 120 S): nothing takes longer than this many real seconds, however heavy it is. From 10 to 600. If vanilla's own time is longer than this, it's left alone.

## Requirements

- The Long Dark (tested on v2.61)
- MelonLoader 0.7.2
- [ModSettings](https://github.com/DigitalzombieTLD/ModSettings)

### Recommended (optional)

- [Walk While Eating](https://github.com/leatherneck6017/TLD-WalkWhileEating), so you can keep walking during the longer meals instead of standing still the whole time

## Compatibility

Works alongside [Walk While Eating](https://github.com/leatherneck6017/TLD-WalkWhileEating). The two don't touch the same things, and a long meal is a lot easier to put up with when you can keep walking.

This mod sets the eating and drinking time itself, so it takes over from other mods that change consumption speed, like Tiny Tweaks. Their consumption-speed option won't have any effect while this mod is setting the time.

## Installation

<details><summary>Instructions</summary>

1. Download the latest release and extract it.
2. Copy the `RealisticEatingTime` folder into your game's `Mods` folder (for example, `E:\SteamLibrary\steamapps\common\TheLongDark\Mods`), so it looks like this:

   ```
   TheLongDark
   └── Mods
       └── RealisticEatingTime
           ├── RealisticEatingTime.dll
           └── manifest.json
   ```

   MelonLoader only loads a mod in a subfolder when `manifest.json` is next to the DLL, so keep both files together.
3. Make sure ModSettings is installed too.
4. Launch the game and set your options under OPTIONS > MOD SETTINGS > REALISTIC EATING TIME.

</details>

## Good to know

- Game time keeps running while the bar does, just like vanilla. A longer meal means more game time goes by, so you'll burn more calories and lose more warmth while you eat. It's more realistic, but pick a safe, warm spot for the big meals.
- The time is worked out when you start eating, from the weight of the item at that moment.
- Drinks are counted at one kilogram per liter.
- Canned food's opening time is unchanged. Only the eating part after it scales.

## Building from Source

<details><summary>Instructions</summary>

1. Clone or open the project in Visual Studio / .NET SDK targeting `net6.0`.
2. Update `TLDPath` in `src/RealisticEatingTime/RealisticEatingTime.csproj` to point to your The Long Dark installation directory (currently set to `E:\SteamLibrary\steamapps\common\TheLongDark`).
3. Build the project so references from `$(TLDPath)\MelonLoader\net6\*.dll`, `$(TLDPath)\MelonLoader\Il2CppAssemblies\*.dll` and `$(TLDPath)\Mods\ModSettings.dll` resolve.
4. On a successful build, `BuildActions.targets` copies `RealisticEatingTime.dll` and `manifest.json` into `Mods\RealisticEatingTime\` automatically.

</details>

## Credits

- Hinterland Studio for creating this amazing game
- Other TLD modders for inspiration and reference materials
- The TLD Modding Discord server for guidance, testing, and feedback
- Modding Framework and Libraries: MelonLoader, Harmony (HarmonyLib), Il2CppInterop, and ModSettings

## Issues

If you encounter any, please report them on the [GitHub Issues](https://github.com/leatherneck6017/TLD-RealisticEatingTime/issues) page or contact me directly on the [TLD Modding Discord](https://discord.gg/tldmodding) (@leatherneck6017).

## AI Disclaimer

AI tools were consulted during the development of this mod as part of my learning process for exploring The Long Dark's IL2CPP APIs and troubleshooting. All code was tested and verified in-game.

## License

This project is open source and available under the [MIT License](LICENSE.txt).
