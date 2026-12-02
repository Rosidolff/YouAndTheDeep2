<div align="center">

# You and the Deep

![You and the Deep](Media/title.jpg)

*In the deep, only your own light keeps the dark away...*

A 2.5D underwater game made in Unity 6 by **Juan Martinez (Rosidolff)**.

**[Play it on itch.io](https://rosidolff.itch.io/you-and-the-deep)** · English · [Español](README.es.md)

</div>

---

## Table of contents

- [Story](#story)
- [How to play](#how-to-play)
- [Controls](#controls)
- [Levels](#levels)
- [Features](#features)
- [The mechanics in action](#the-mechanics-in-action)
- [Technical details](#technical-details)
- [Credits](#credits)

## Story

Deep, a small exploration submarine, loses contact with the surface in the middle of a dive. The radio goes silent and the surface is too far away: now it is only you and the deep. No sunlight reaches down there. You only see what your head light shows, and the light eats your battery.

Far below, a strange light seeps through cracks in the rock. Each crack takes you deeper, closer to where that light comes from. Every battery you find is more time with light, and every torpedo is one less rock between you and the next crack. Whatever you keep at the end is your score.

## How to play

Reach the crack of light at the end of each level without running out of battery.

- **Light is your fuel.** The head light drains your battery. Without it you can barely see anything, only the glowing orbs that give you new batteries.
- **Torpedoes open the way.** Shoot breakable rocks and enemies.
- **Save resources.** Each torpedo kept is worth 20 points and each second of battery left is worth 3 points.
- **Dying costs you.** You go back to the last checkpoint with only your base battery and base torpedoes. Everything you had gathered stays at the bottom.

![Gameplay](Media/movimiento.gif)

## Controls

| Action | Input |
|---|---|
| Move | WASD / arrow keys |
| Fire a torpedo towards the mouse | Left click |
| Head light on / off | Right click |
| Ring lights all around the hull (twice the battery) | F |
| Pause | Esc |

## Levels

| # | Level | Description |
|:-:|---|---|
| 1 | **Tutorial** | Learn to move, light the way and shoot. |
| 2 | **Ruins** | A sunken temple full of rocks to break. |
| 3 | **The Caves** | Dark tunnels and old bones. The hardest one. |

![Levels](Media/levels.jpg)

## Features

**New mechanics**
- A battery-powered head light that you need in order to see.
- Torpedoes aimed with the mouse that break rocks and defeat enemies.

**Gameplay**
- Moving obstacles: a rising red rock, stretching mushrooms and inflating sea urchins.
- Breakable rocks that block the way.
- Power-ups: health, torpedoes and batteries (the fuel of the game).
- Enemies: crabs, seahorses, puffers, shrimps, octopuses and cuttlefish, with spawn zones.
- Checkpoints. The best score of each level and the highest level reached are saved.

**Menus and presentation**
- Main menu, level select (levels unlock as you play), submarine colour select, settings and credits.
- Pause menu with a volume board (Master, Music, SFX) that is saved between games.
- Post-processing (bloom, vignette, colour grading) and dynamic lighting.
- English and Spanish, switchable from the settings.

## The mechanics in action

| Head light (right click) | Ring lights (F, twice the battery) |
|:-:|:-:|
| ![Head light](Media/luz_frontal.gif) | ![Ring lights](Media/luz_anillo.gif) |
| **Torpedoes aimed with the mouse** | **Power-ups: batteries and torpedoes** |
| ![Torpedoes](Media/torpedo.gif) | ![Power-ups](Media/recargas.gif) |
| **The reef** | **The ruins** |
| ![Reef](Media/dron_arrecife.gif) | ![Ruins](Media/dron_ruinas.gif) |

![Enemies](Media/enemies.jpg)

## Technical details

| | |
|---|---|
| Engine | Unity 6 (6000.6.3f1) |
| Render pipeline | Universal Render Pipeline (URP) |
| Platforms | Windows and WebGL (browser) |
| Languages | English, Spanish |

## Credits

| Role | Credit |
|---|---|
| Game design & development | **Juan Martinez (Rosidolff)** |
| Submarine model | Juan Martinez (Rosidolff) |
| Based on | The project *RocketBoost3D* by Sergio Banderas |
| Music | *Underwater* by Cleyton Kauffman, *Aquaria* by cynicmusic, *Nautilus* by poinl (CC0) |
| Sound effects | OpenGameArt (CC0) |
| Sea creatures and scenery | Free packs from the Unity Asset Store |
| Textures | Poly Haven and OpenGameArt (CC0) |
| Tools | Unity 6, DOTween by Demigiant |

The full list with every author and license is in [Assets/Docs/Credits.md](Assets/Docs/Credits.md).
