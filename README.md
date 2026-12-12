# Knight's Stand

A third-person, over-the-shoulder wave-survival combat game built in Unity. Play as a knight with a sword and survive three waves of skeleton enemies in a playground arena.

**Developer:** Sarthak Kanade

- **Play in browser:** https://play.unity.com/en/games/3ec9b631-a9b4-406c-a7b6-d67b0b75ac20/knights-stand
- **GitHub:** https://github.com/SarthakKanade/IICT_Assignment
- **Video overview:** https://drive.google.com/drive/folders/1EOjw1hcKmS1pgz7ko4G0JLncVozN3ihM?usp=sharing

## Gameplay

Eliminate every enemy across three waves without losing all 3 health points or falling off the arena.

| Wave | Enemies |
|---|---:|
| 1 | 3 |
| 2 | 5 |
| 3 | 7 |

- The player has 3 health points; each skeleton has 1 and dies to a single sword hit.
- Enemies spawn one second apart from four spawn points and chase the player using NavMesh navigation.
- Clearing all waves shows **YOU WIN!**. Losing all health or falling below y = -5 shows **YOU LOSE!**.
- Both end screens show the final time with **RESTART** and **MAIN MENU** options.

## Controls

| Input | Action |
|---|---|
| W / A / S / D | Camera-relative movement |
| Mouse | Rotate the camera |
| Left Click | Sword attack |
| Space | Jump |

## Features

- Wave-based enemy spawning with NavMesh-validated spawn points
- Three-state enemy AI (Chase, Attack, Dead)
- Animation-event-driven melee combat using `Physics.OverlapSphere`
- Shared `Health` component with the `IDamageable` interface
- Event-driven HUD: timer, wave, enemies remaining, and health
- Red hurt overlay and hurt sound effect on damage
- Out-of-bounds fall detection
- Centralized `AudioManager`

## Project Structure

| Script | Responsibility |
|---|---|
| `IDamageable.cs` | Common damage interface |
| `Health.cs` | Health, damage, and death events |
| `PlayerController.cs` | Movement, jumping, gravity, fall detection |
| `CameraOrbit.cs` | Mouse-based camera rotation |
| `PlayerCombat.cs` | Attack input, cooldown, hit detection |
| `AnimationEventRelay.cs` | Forwards animation events to combat |
| `EnemyAI.cs` | Enemy FSM and NavMesh navigation |
| `WaveManager.cs` | Wave spawning and progression |
| `GameManager.cs` | Game states, countdown, timer, scene flow |
| `GameUI.cs` | Menus, HUD, banners, hurt overlay |
| `AudioManager.cs` | Centralized sound-effect playback |

## Tech

- **Engine:** Unity 6000.3.9f1 (main scene: `Demo.unity`)
- **Render pipeline:** URP 17.3.0
- **Packages:** Cinemachine 3.1.8, Input System 1.18.0, AI Navigation 2.0.10

## Assets & Credits

| Asset | Use | Source |
|---|---|---|
| KayKit Adventurers | Knight model | https://kaylousberg.itch.io/kaykit-adventurers |
| KayKit Skeletons | Skeleton enemies | https://kaylousberg.itch.io/kaykit-skeletons |
| KayKit Character Animations | Player and enemy animations | https://kaylousberg.itch.io/kaykit-character-animations |
| Playground Low Poly | Arena environment | https://assetstore.unity.com/packages/3d/environments/playground-low-poly-191533 |
| Pixabay Sound Effects | Player hurt sound | https://pixabay.com/sound-effects/film-special-effects-characterouch2-163912/ |

## AI Assistance Disclosure

Limited AI assistance was used during development, primarily for technical discussions, exploring implementation approaches, C# syntax clarification, and documentation formatting. The project implementation, architecture decisions, gameplay logic, debugging, and testing were carried out and verified in the Unity Editor.
