# Viva Guide

## Hierarchy (Gameplay scene)
| Parent > object | Scripts | Components |
|---|---|---|
| Cameras > Main Camera | CameraFollow | Camera, AudioListener |
| Lighting > Sun Light | - | Directional Light |
| Environment > Ground, Bridge, Walls, Trees, Bushes | - | BoxColliders on floor, bridge, walls |
| Player > Adventurer | PlayerController, HealthManager | Rigidbody, CapsuleCollider, tag Player |
| Player > Adventurer > Model > Rig | - | Animator |
| Player > Adventurer > Feet | - | empty point for the ground check |
| Gameplay Objects > Treasures > Gem 1..15 | Treasure | SphereCollider (trigger) |
| Gameplay Objects > Health Pickups | HealthPickup | BoxCollider (trigger) |
| Gameplay Objects > Obstacles > Rock, Wooden Barrier | Obstacle | BoxCollider (solid) |
| Gameplay Objects > Obstacles > Spike Trap | Obstacle | BoxCollider (trigger) |
| Gameplay Objects > River | Obstacle (has Respawn Point) | BoxCollider (trigger) |
| Gameplay Objects > Jungle Exit | ExitGate | BoxCollider (trigger) |
| Enemies > Wild Boar 1..4 | EnemyPatrol | BoxCollider (trigger), kinematic Rigidbody |
| Game Managers > Game Manager | GameManager | - |
| Game Managers > Event System | - | EventSystem, InputSystemUIInputModule |
| Canvas | UIManager | Canvas, CanvasScaler, GraphicRaycaster |
| Canvas > HUD, Pause Panel | FadeIn (Pause Panel) | Text, Image, Button |
| Audio > Audio Manager | AudioManager | AudioSource |

**MainMenu scene:** Cameras, Lighting, Environment, Game Managers, Canvas (MainMenu script) > Menu Panel, Instructions Panel.
**Result scene:** same layout; Canvas has ResultScreen > Result Panel. One scene shows both Win and Game Over.

## How it works (say it like this)
- **Move:** `Update` reads keys into `moveDirection`; `FixedUpdate` sets the Rigidbody's `linearVelocity` to direction x `moveSpeed`.
- **Jump:** Space works only when `isGrounded`. A small sphere at the feet checks for something solid. Upward velocity becomes `jumpForce`.
- **Treasure:** the gem is a trigger. `OnTriggerEnter` checks the Player tag, adds score, plays a sound, destroys the gem.
- **Collisions:** solid collider calls `OnCollisionEnter` (you bump into it). Trigger calls `OnTriggerEnter` (you pass through). One of the two objects needs a Rigidbody; here the player has one.
- **Score:** GameManager changes the number, then tells UIManager to show it.
- **Health:** HealthManager subtracts damage, gives 1.5 seconds of safety, updates the bar.
- **Animation:** code sets `Speed`, `IsGrounded`, `Hurt`, `Die`; the Animator's transitions choose the clip.
- **Win:** reach the exit with enough gems. **Lose:** health is 0. Both load the Result scene, which reads the static `playerWon`.
- **Pause:** `Time.timeScale = 0` freezes time; 1 resumes.
- **static instance:** lets any script write `GameManager.instance...` without dragging references. Prefabs need this.

## Scripts
| Script | Job |
|---|---|
| PlayerController | movement, jump, respawn |
| HealthManager | damage, healing, death |
| GameManager | score, gems, win/lose, difficulty |
| UIManager | HUD, messages, pause menu |
| AudioManager | four sounds |
| Treasure / HealthPickup | collectables |
| Obstacle | anything that hurts |
| EnemyPatrol | boar movement and stomp |
| ExitGate | finish check |
| CameraFollow | camera |
| MainMenu / ResultScreen | menu and end buttons |
| FadeIn | panel transition |
| Editor/JungleBuilder | setup tool only, not in the build. It uses more advanced editor code; you can say it only creates the content. |

## Change values (select the object, edit the Inspector)
| Want | Object > field |
|---|---|
| Speed, jump | Adventurer > Move Speed, Jump Force |
| Health | Adventurer > Max Health |
| Gems needed | Game Manager > Required Treasures (also edit the "10" in the Instructions Text) |
| Gem points | Treasure prefab > Value |
| Enemy speed | JungleEnemy prefab > Speed |
| Difficulty | Game Manager > Enemy Speed Multiplier, Extra Damage |

An Inspector value overrides the default written in the script.

## Add things
- **Gem / rock / boar:** drag the prefab from `Assets/Prefabs` onto its parent in the Hierarchy, rename it, move it. (Or Ctrl+D a copy and rename.)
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
- **Any new interactive object:** GameObject > 3D Object > Cube, rename it, place it under Gameplay Objects, then either tick **Is Trigger** and add a script with `OnTriggerEnter`, or keep it solid and add **Obstacle**.
- **New character:** import a free model, put it as a child of `Adventurer > Model`, disable `Rig`, drag the new Animator into the Animator field of both PlayerController and HealthManager. Its controller needs the same four parameters. A Humanoid model needs its own Humanoid clips; the current clips only fit the block character.
- **New animation:** select Rig, Window > Animation > Animation, Create New Clip. Window > Animation > Animator: add a Trigger parameter, a transition from Any State, and call `animator.SetTrigger("Name")` in code.
- **Change an animation:** select Rig, pick the clip in the Animation window, move the keys.
