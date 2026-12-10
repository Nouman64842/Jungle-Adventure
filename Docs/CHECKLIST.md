# Requirements checklist
Source: the project brief. The teacher's PDF was not supplied, so check it against this list.
"Written" = implemented in code, NOT yet run in Unity.

| Requirement | Where | Status | Tested by me |
|---|---|---|---|
| 3+ scenes | MainMenu, Gameplay, Result | Written | [ ] |
| Controllable player | Adventurer | Written | [ ] |
| 5+ interactive objects | gem, pickup, rock, fence, spikes, river, boar, exit | Written | [ ] |
| 5+ scripts | 14 gameplay scripts | Written | [ ] |
| 3+ prefabs | 8 prefabs | Written | [ ] |
| 2+ input actions | move, jump, pause | Written | [ ] |
| 2+ collisions | solid and trigger | Written | [ ] |
| Rigidbody and colliders | player, boars, objects | Written | [ ] |
| 2+ animations | Idle, Run, Jump, Hurt, Die | Written | [ ] |
| 4+ UI elements | texts, bar, buttons, panels | Written | [ ] |
| 5+ mechanics | move, jump, collect, damage, heal, stomp, locked exit, pause | Written | [ ] |
| Progress tracking | score, gems, health | Written | [ ] |
| 2+ sounds | collect, jump, hurt, win | Written | [ ] |
| Windows build | menu item 2 | Needs your PC | [ ] |

## Test steps
- [ ] Console has no red errors after Create Game
- [ ] Menu: Play, Instructions, Back, Exit
- [ ] Move, jump, diagonal movement
- [ ] Gem collection updates score and count, plays sound
- [ ] Rock, fence, spikes lower health; boar hurts from side, dies from above
- [ ] Health pickup heals (not when full)
- [ ] River: lose health, respawn before bridge
- [ ] Exit locked under 10 gems, wins with 10
- [ ] Health 0 shows death animation, then Game Over
- [ ] Pause, Resume, Restart, Main Menu
- [ ] Idle, Run, Jump, Hurt, Die animations
- [ ] Built .exe launches and is playable
