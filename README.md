# You and the Deep

A 2.5D underwater game made in Unity 6 (6000.6.3f1, URP). You pilot **Deep**, a small submarine, through dark caves looking for the source of a strange light. Your head light is your life: without battery you only see the glowing orbs that recharge it. Torpedoes and battery left at the end of each level are your score.

Final project of the 2.5D course, derived from the course projects **RocketBoost3D** (gameplay) and **SnowSurfer** (menus and progression).

## Controls

| Action | Input |
|---|---|
| Move | WASD / arrow keys / left stick |
| Fire a torpedo towards the mouse | Left click |
| Head light on / off | Right click |
| Lights all around the submarine instead of the head light (twice the battery) | F |
| Pause | Esc |

## Features

- Menu, level select (unlocks as you play), submarine colour select, settings and credits.
- Three levels built with Unity Terrain and a perspective parallax background.
- Moving obstacles (a rising red rock, stretching mushrooms, sea urchins, rotating rock bars) and breakable rocks.
- Power ups: health, torpedoes and battery (the fuel of the game).
- Volume board with Master, Music and SFX, saved between games.
- Pause menu.
- Saves the best score of each level and the highest level reached, with checkpoints inside each level.
- Enemy spawn zones with crabs, seahorses, puffers, shrimps, octopuses and cuttlefish.
- Post processing (bloom, vignette, colour grading) and dynamic lighting.
- New features: a battery-powered head light that is needed to see, and torpedoes aimed with the mouse that break rocks to open the way.

## Score

Each torpedo kept is worth 20 points and each second of battery left is worth 3 points.

## Project structure

`Assets/Scripts` (all game scripts), `Prefabs`, `Scenes`, `PowerUps`, `Audio`, `Particles`, `Material`, `Models`, `Terrain`, `YouAndTheDeepAssets` (third-party art, music and sound), `Docs/Desviaciones.md` (differences from the course projects).

## Links

- itch.io: _pending_
- Gameplay video (Canva): _pending_

## Credits

Game design and development: Pepito. Programming assistance: Claude (Anthropic). Based on the RocketBoost3D and SnowSurfer course projects. Sea creatures, environment, music and sound effects come from third-party asset packs (list pending).
