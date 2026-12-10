# Changelog

## [Unreleased] - 09-Dec-26

- The mouse pointer is now hidden while the eating or drinking bar runs. Vanilla leaves it on screen during progress bars, and it stands out once a meal takes longer. This includes the CLICK/PRESS interaction type under OPTIONS > ACCESSIBILITY, where vanilla always shows it. You cancel with ESC or the gamepad button, so the pointer isn't needed.
- The pointer still shows when the game is paused or any other menu is open.
- The log now notes when the pointer gets hidden or why it didn't, with lines starting with "Cursor:".
- Fixed drinking water not taking longer. The game's DRINK action tells the drinking code to use the whole supply, and the mod read that as nothing to drink, so it left the time alone. Drinks like tea and coffee were fine.

## [1.0.0] - 09-Dec-26

- First version of Realistic Eating Time: eating and drinking take longer the more you eat or drink.
- Eating time follows the weight of the food, 90 game seconds per 0.1 kg by default. Drinking time follows the amount, 12 game seconds per 0.1 L by default.
- Uses the amount you're actually about to eat or drink, so a nearly full stomach or a mostly quenched thirst gets a shorter time.
- A meal is never shorter than vanilla, and the time is kept between a minimum (3 s) and a maximum (120 s) of real seconds.
- Converts game seconds to real seconds using the day length, so custom day lengths work.
- Logs one line per meal with the item, the weight or liters, and the old and new times.
- Logs another line when eating or drinking ends, finished or canceled, with the calories gained out of the planned amount (and liters for drinks and water).
- Takes over eating and drinking speed, so it overrides mods that change consumption speed, like Tiny Tweaks.
- Settings live in OPTIONS > MOD SETTINGS > REALISTIC EATING TIME and are saved to `Mods/RealisticEatingTime/RealisticEatingTime.json` (requires ModSettings).
- Works alongside Walk While Eating.
