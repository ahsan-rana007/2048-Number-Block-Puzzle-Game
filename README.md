# 2048 Number Block Puzzle Game

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/2048-Number-Block-Puzzle-Game/)**

A Unity mobile puzzle game that mixes 2048-style number merging with drag-and-drop block placement. Drag numbered tiles onto the board, merge matching values to grow bigger numbers, and keep the grid from filling up as new rows are added.

## Gameplay / Features

- Drag-and-drop numbered tiles (`DraggableItem`, `TileBoard`, `TileGrid`) with merge logic for equal values
- New tile rows are added over time, so the board keeps filling and pressure builds
- Score tracking with game-over detection when no moves remain
- Rewarded-ad continue to restart after a game over, plus banner and interstitial ads
- Main menu with sound/music toggles, share and rate buttons
- Loading/splash flow before the main menu

## Tech Stack

- Unity 2021.3.12f1
- C#
- Universal Render Pipeline, TextMesh Pro, uGUI
- Google Mobile Ads (AdMob)

## Project Structure

- `Assets/Scripts — gameplay code: Tile, TileBoard, TileGrid, GameManager, DraggableItem`
- `Assets/Scenes — loading, MainMenu and 2048 scenes`
- `Assets/Tiles, Assets/Prefabs, Assets/Sprites — tile prefabs and artwork`
- `Assets/SFX — sound effects`

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/ahsan-rana007/2048-Number-Block-Puzzle-Game.git
   ```
2. Open the project folder in Unity Hub with the editor version listed above.
3. Open `Assets/Scenes/loading.unity` (the first scene in Build Settings) and press Play.
4. For an Android build, switch the platform in Build Settings and configure your own signing keystore (keystores are not included in this repo).

## Notes

- AdMob app and ad-unit IDs are replaced with placeholders (`YOUR_ADMOB_APP_ID`, `YOUR_ADMOB_AD_UNIT_ID`) — add your own IDs before publishing.
- No signing keystore is included.
