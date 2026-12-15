# Forest Run

Forest Run is a junior educational project for becoming familiar with programming fundamentals and object-oriented programming (OOP), built as a Unity 3D arcade driving prototype. Steer through an endless run, avoid obstacles, collect power-ups, and try to beat the saved high score as the pace increases.

## Requirements

- Unity 6.0.52f1

## Run the project

1. Open this repository as a Unity project.
2. Open `Assets/Scenes/0_Menu.unity`.
3. Enter Play mode, enter a player name, and start a run.

The gameplay scene is `Assets/Scenes/1_DodgeObstacles.unity`; both scenes are included in the project's build settings.

## Controls

- **Left / Right** (or the Horizontal axis) — steer laterally.
- **W / S** (or the Vertical axis) — move forward or backward within the lane.
- **Space** — drift while steering; drifting consumes fuel.
- **F** — use a collected bomb to clear obstacles.

## Gameplay

- Dodge randomly spawned obstacles and collect fuel, invulnerability, and bomb power-ups.
- Score increases over time and from collecting power-ups. Obstacle frequency and world speed increase during a run.
- The menu displays the saved high score and top speed. High-score data is stored locally in Unity's `Application.persistentDataPath` as `savefile.json`.

## Project structure

- `Assets/_Scripts/` — player movement, obstacle and power-up spawning, game flow, UI, and score persistence.
- `Assets/Scenes/0_Menu.unity` — name entry and main menu.
- `Assets/Scenes/1_DodgeObstacles.unity` — main gameplay scene.
- `Assets/Scenes/TestingScene.unity` — additional testing scene.
