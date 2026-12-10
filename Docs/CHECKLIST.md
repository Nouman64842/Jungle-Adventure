# Requirements checklist
Source: the project brief. The teacher's PDF was not supplied, so check it against this list.
"Written" = implemented in code, NOT yet run in Unity.

| Requirement | Where | Status | Tested by me |
|---|---|---|---|
| 3+ scenes | MainMenu, Gameplay, Result | Written | [ ] |
| Controllable player | Adventurer | Written | [ ] |
| 5+ interactive objects | coins, keys, traps, enemies, gates, chests, levers, checkpoints | Written | [ ] |
| 5+ scripts | 19 gameplay scripts | Written | [ ] |
| 3+ prefabs | 16 prefabs | Written | [ ] |
| 2+ input actions | move, sprint, jump, interact, pause | Written | [ ] |
| 2+ collisions | solid and trigger | Written | [ ] |
| Rigidbody and colliders | player, boars, objects | Written | [ ] |
| 2+ animations | Idle, Walk, Run, Jump, Hurt, Die | Written | [ ] |
| 4+ UI elements | texts, bar, buttons, panels | Written | [ ] |
| 5+ mechanics | sprint, jump, collect, keys/gates, traps, stomp, checkpoints, lever puzzle, final chest | Written | [ ] |
| Progress tracking | score, coins, gems, keys, hearts, lives, objective | Written | [ ] |
| 2+ sounds | collect, jump, hurt, win, door, checkpoint | Written | [ ] |
| Windows build | menu item 2 | Needs your PC | [ ] |

## Test steps
- [ ] No red errors in Console after Create Game
- [ ] Menu buttons work; instructions show all controls
- [ ] Walk, sprint, jump; Idle, Walk, Run, Jump animations
- [ ] Coins and gems update the HUD
- [ ] Key on the rock opens Gate 1 (E) and the Bonus Chest
- [ ] Traps, logs and enemies remove one heart
- [ ] 0 hearts: lose a life, return to flag; 0 lives: Game Over
- [ ] River and lava return you to the flag
- [ ] Second key opens Gate 2
- [ ] Levers: wrong order resets; Green, Red, Blue opens Gate 3
- [ ] Final chest needs 3 keys and 8 gems, then winning screen
- [ ] Pause, Resume, Restart, Main Menu; all sounds
- [ ] Windows .exe launches and can be finished
