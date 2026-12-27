# Sweet Bonanza

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Sweet-Bonanza/)**

A sweet-themed match-3 puzzle game built in Unity. Players swipe candies on a grid board to line up matches, trigger chain reactions and special bombs, and play against a bet/credit system with a money multiplier.

## Gameplay / Features

- Swipe-based match-3 board with match detection, board refill and cascading matches (`Board`, `FindMatches`, `SwipeController`)
- Special pieces: row bombs, column bombs and colour bombs created from bigger matches (`Dot`)
- Bet, credit and win tracking with an adjustable money multiplier (`GameData`, `moneyMultiplier`)
- Loading scene plus main game scene, particle effects on tile destruction and a dedicated sound manager
- DOTween-powered animations and TextMesh Pro UI

## Tech Stack

- Unity 2021.3.12f1
- C#
- Unity Ads, Unity Purchasing and Analytics packages
- DOTween
- TextMesh Pro / uGUI

## Project Structure

- `Assets/Scripts/` — board, matching, swipe, game-data and sound logic
- `Assets/Scenes/` — `loading.unity` and `Main.unity`
- `Assets/Art/`, `Assets/newArt/`, `Assets/Prefabs/`, `Assets/Animations/` — candy art, prefabs and animation
- `Packages/manifest.json` — package dependencies

## Getting Started

1. Clone this repository.
2. Open the project folder in Unity Hub using the Unity version listed above (or a compatible newer 2021/2022 LTS release).
3. Let Unity import the assets and resolve packages from `Packages/manifest.json`.
4. Open the main scene listed in the project structure and press Play in the Editor.
5. For a device build, switch the platform in Build Settings (Android is the primary target for these mobile projects) and build as usual.

## Notes

- No ad IDs were present in the original project files that were scrubbed for this repository; configure your own ad/IAP identifiers before publishing.
