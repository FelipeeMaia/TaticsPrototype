# Tactics Prototype

A 3D turn-based tactics prototype built in Unity and C#. The prototype explores planning a turn by queuing movement and attack commands before executing them.

[Play the WebGL demo on itch.io](https://brisantino.itch.io/tactics-prototype)

![A turn in Tactics Prototype, from planning to execution](docs/tactics.gif.gif)

## How to play

- Use **W, A, S, D** to move the camera.
- Queue movement and attack commands using the in-game controls.
- Use the **blue arrows** to remove commands before committing to the turn.
- Click the **green arrow** to execute the queued commands.

## Implementation

- **Grid-based movement** uses grid calculations to position units on the board.
- **Command pattern** represents movement and attacks as individual actions. The queue lets players plan a sequence, revise it, and then execute it.
- **Turn order UI** shows which unit acts next so players can follow the flow of combat.

## Run locally

The repository uses **Unity 6000.3.0f1**, as recorded in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).

```sh
git clone https://github.com/FelipeeMaia/TaticsPrototype.git
```

1. Open the cloned `TaticsPrototype` folder in Unity Hub.
2. In Unity, open `Assets/Scenes/SampleScene.unity`.
3. Press **Play** in the editor.

## Status

Playable prototype by [Felipe Maia](https://github.com/FelipeeMaia).
