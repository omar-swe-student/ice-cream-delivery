# Ice Cream Delivery

A small top-down 2D driving game made in Unity. You drive an ice cream van around a neighbourhood, pick up ice cream from the road and deliver it to hungry monsters.

**[Play it in your browser](https://omar-swe-student.github.io/ice-cream-delivery/)** (needs a computer with a keyboard)

![The ice cream van carrying an ice cream towards a monster](docs/screenshot.png)

## How to play

| Key | Action |
| --- | --- |
| W / S | Drive forward / backward |
| A / D | Turn left / right |

- Drive over an ice cream to pick it up. You can carry one at a time, and the van leaves a particle trail while you are carrying.
- Drive to any monster to deliver it.
- Speed pickups make the van twice as fast until you crash into something.

There are 14 ice creams, 6 monsters and 6 speed pickups on the map.

## How it works

- `Assets/Scripts/Driver.cs` reads the keyboard through Unity's Input System, moves and turns the van, and turns the speed boost and its on-screen text on and off.
- `Assets/Scripts/Delivery.cs` tracks whether the van is carrying an ice cream, using 2D trigger colliders and tags.
- Ice creams, monsters and speed pickups are prefabs, and a Cinemachine camera follows the van.

Built with Unity 6 (6000.2.0f1), C#, the Universal Render Pipeline (2D), Cinemachine and TextMesh Pro.

## Opening the project

The separate image files are not in this repository, because they belong to an art pack by GameDev.tv. The code, scene and prefabs are all here. To open the game with its art, copy the pack's images into `Assets/GameDev.tv - Delivery Dash Assets/` **before** opening the project in Unity, then open `Assets/Scenes/SampleScene.unity`.

The `docs` folder holds the web build that runs on GitHub Pages.

## Credits

- Art: "Delivery Dash" asset pack, Copyright 2025 GameDev.tv, used under the [GameDev.tv asset licence](Assets/GameDev.tv%20-%20Delivery%20Dash%20Assets/GameDev.tv%20Asset%20License%20Agreement.txt).
- Font: Bangers, under the SIL Open Font License.
