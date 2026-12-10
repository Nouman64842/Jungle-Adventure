# Viva Guide

## Hierarchy (Gameplay scene)
| Parent > object | Scripts | Components |
|---|---|---|
| Cameras > Main Camera | CameraFollow | Camera, AudioListener |
| Lighting > Sun Light | - | Directional Light (torch lights are in Environment > Ancient Temple) |
| Environment | - | floors, bridge, stones, trees, temple, walls (BoxColliders) |
| Player > Adventurer | PlayerController, PlayerHealth | Rigidbody, CapsuleCollider, tag Player |
| Player > Adventurer > Model > Rig | - | Animator |
| Collectibles > Coins, Gems | TreasureCollectible | SphereCollider (trigger) |
| Collectibles > Keys | KeyPickup | BoxCollider (trigger) |
| Collectibles > Health Pickups | HealthPickup | BoxCollider (trigger) |
| Obstacles > Rock, Wooden Barrier | TrapController | BoxCollider (solid) |
| Obstacles > Spike Trap, River, Lava Pit | TrapController | BoxCollider (trigger) |
| Obstacles > Swinging Log | TrapController, MovingObstacle | trigger, kinematic Rigidbody |
| Enemies > Wild Boar, Temple Guardian | EnemyPatrol | trigger, kinematic Rigidbody |
| Interactables > Gate 1, 2, 3 | DoorController | trigger zone; solid children |
| Interactables > Bonus Chest, Lost Treasure Chest | ChestController | trigger zone |
| Interactables > Lever Puzzle | LeverPuzzle | - |
| Interactables > Lever Puzzle > Red/Green/Blue Lever | Lever | trigger zone |
| Checkpoints > Checkpoint 1-4 | Checkpoint | BoxCollider (trigger) |
| Game Managers > Game Manager | GameManager | - |
| Game Managers > Checkpoint Manager | CheckpointManager | - |
| Game Managers > Event System | - | InputSystemUIInputModule |
| Canvas | UIManager | Canvas, CanvasScaler, GraphicRaycaster |
| Audio > Audio Manager | AudioManager | AudioSource |

**MainMenu / Result scenes:** Cameras, Lighting, Environment, Game Managers, Canvas (MainMenu or ResultScreen script).
One Result scene shows either the winning screen or Game Over.

## How it works
- **Move / sprint:** `Update` reads keys; `FixedUpdate` sets `linearVelocity` using `moveSpeed`, or `sprintSpeed` while Shift is held.
- **Jump:** only when a small sphere at the feet touches something solid.
- **Coins, gems, keys:** triggers. They tell GameManager, which updates the counters, then they are destroyed.
- **Health:** PlayerHealth removes hearts and gives 1.5 s of safety.
- **Lives and checkpoints:** a flag saves its spawn point in CheckpointManager. At 0 hearts you lose a life and return there. River and lava send you there at once.
- **Collisions:** solid colliders call `OnCollisionEnter`; triggers call `OnTriggerEnter`.
- **Enemy patrol:** moves along X and turns at `patrolDistance`. Landing on top defeats it.
- **E interaction:** the trigger zone sets `playerNear`; `Update` then waits for E.
- **Gates and chests:** compare your key (and gem) count with the required numbers.
- **Puzzle:** `correctOrder` is {2,1,3} = Green, Red, Blue. A wrong lever resets all.
- **Animation:** `Speed` 0 idle, 1 walk, 2 run; plus `IsGrounded`, `Hurt`, `Die`, `Revive`.
- **Game states:** playing, paused (`Time.timeScale = 0`), won, lost. Win and lose load the Result scene.

## Scripts
| Script | Job |
|---|---|
| PlayerController | walk, sprint, jump |
| PlayerHealth | hearts |
| CheckpointManager / Checkpoint | lives, respawn / flag |
| GameManager | score, items, win, lose |
| UIManager | HUD, prompts, pause |
| AudioManager | six sounds |
| TreasureCollectible, KeyPickup, HealthPickup | pickups |
| TrapController, MovingObstacle | damage / back-and-forth motion |
| EnemyPatrol | enemies |
| DoorController, ChestController | locked objects |
| Lever, LeverPuzzle | puzzle |
| CameraFollow, MainMenu, ResultScreen, FadeIn | camera, screens, transition |
| Editor/JungleBuilder | creates the content once; not part of the game |

## Change values (select the object, edit the Inspector)
| Want | Object > field |
|---|---|
| Speed, sprint, jump | Adventurer > Move Speed, Sprint Speed, Jump Force |
| Maximum health (up to 8) | Adventurer > Max Health |
| Lives | Checkpoint Manager > Lives |
| Keys / gems needed | a Gate or Chest > Required Keys, Required Gems (also edit the HUD objective and instructions text) |
| Coin / gem value | Coin or Gem prefab > Value |
| Damage | trap or enemy > Damage |
| Enemy speed | enemy prefab > Speed |
| Difficulty | Game Manager > Enemy Speed Multiplier, Extra Damage |
| Checkpoint position | move the Checkpoint object |
| Puzzle order | Lever Puzzle > Correct Order (also recolour the Clue Jewels) |

An Inspector value overrides the default written in the script.

## Add things
- **Coin / rock / enemy:** drag the prefab from `Assets/Prefabs` onto its parent in the Hierarchy, rename it, move it. (Or Ctrl+D a copy and rename.)
- **New power-up (speed boost):** duplicate the HealthPickup prefab, remove its HealthPickup script, add `SpeedPickup.cs`:
```csharp
using UnityEngine;

public class SpeedPickup : MonoBehaviour
{
    public float extraSpeed = 3f;

    void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null) return;
        player.moveSpeed += extraSpeed;
        Destroy(gameObject);
    }
}
```
- **Any new interactive object:** GameObject > 3D Object > Cube, rename it, place it under Interactables, then either tick **Is Trigger** and add a script with `OnTriggerEnter`, or keep it solid and add **TrapController**.
- **New character:** import a free model, put it as a child of `Adventurer > Model`, disable `Rig`, drag the new Animator into the Animator field of PlayerController, PlayerHealth and CheckpointManager. Its controller needs the same five parameters. A Humanoid model needs its own Humanoid clips; the current clips only fit the block character.
- **New animation:** select Rig, Window > Animation > Animation, Create New Clip. Window > Animation > Animator: add a Trigger parameter, a transition from Any State, and call `animator.SetTrigger("Name")` in code.
- **Change an animation:** select Rig, pick the clip in the Animation window, move the keys.
