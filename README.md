Run It

Parkour and running game.

Name: Abdurrahman Mohammed Uthman Imran Khan
Student No: 2504040020
GitHub: AMUkent
Unity version: 6000.4.1f1
Figma board: https://www.figma.com/design/lE0boKWDOGWuEJyloU8eOn/Run-It?node-id=2-12&t=g2JbPoBAtMRsDWaj-1
Gameplay video: `Video/Abdurrahman-Imran-Khan-Gameplay.mp4`

## 1. Concept
Players run an obstacle course using skills like jump, double jump, dash and speed up to complete levels. Players also can collect boxes that have unique buffs and abilities that make runs easier. Each run has its own challenge: time limit (reach finishing point before timer ends), timed run (reach finishing point as fast as possible to receive most points), and collect a target number of stars before reaching the finishing point.

## 2. Core Mechanic
- The Player: Moves left/right, jumps, double jumps, dashes, and collects boxes/buffs each run.
- Win when: Reaches the finishing point while meeting the run requirements.
- Lose when: Fails to meet requirements, hits hazards/falls and runs out of lives, or runs out of time.

## 3. Controls
| Key / Input | Action |
|---|---|
| A / D or Left / Right | Move left / right |
| Space | Jump / Double jump |
| Left Shift | Dash |
| ESC | Pause |
| Mouse | UI buttons (Play, Settings, Resume, Restart, Main Menu, Quit) |

## 4. UI Vision
The UI should feel intense as players have pressure to complete a run while trying to meet a requirement.

Inspiration from Games:
- Vector: The intense feeling when running through the environment while sticking to a time factor, fluid parkour movement, running and sliding.
- Neon White: Fast pace feeling when playing and unlocking new abilities each run.
- Hollow Knight and Dead Cells: Rouge-style gameplay feel and use of abilities (no combat in Run It).

The UI gives the player a sense of direction. Players can tell where they must go each run, and they can see what is on the line (timer, lives, score/progress).

## 5. Style Guide
| Item | Value |
|---|---|
| Font(s) | Inter Bold/Regular (Titles and UI), IBM Plex Mono Medium (Timing and Stats) |
| Colours | #101216 / #1C2128 (Surfaces), #FF723E (Signals, action and route cues), #FFFFFF (Text) |
| Button Style | Rounded, Filled Primary, Outlined Secondary |
| Reference Resolution | 1920 x 1080 |

## 6. Project Structure
```
Assets/
  Scenes/    Splash.unity, MainMenu.unity, Game.unity
  Scripts/
  Art/UI/
  Fonts/
  Prefabs/
  Audio/
  Sprites/
  Plugins/   (DOTween - kept in place)
Video/       Abdurrahman-Imran-Khan-Gameplay.mp4
```
- Scenes in Build order: 0 Splash · 1 MainMenu · 2 Game
- Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Play.png`, `PauseMenu.cs`)

## 7. Screen List
| # | Screen | What's on it | Goes to | Status |
|---|---|---|---|---|
| 1 | Splash | Logo, loading bar | Main Menu (auto) | Done |
| 2 | Main Menu | Title, Play, Settings, Quit | Game Play, Settings | Done |
| 3 | Settings | Volume slider, music toggle, quality dropdown, Back | Main Menu / Pause | Done |
| 4 | Game Play (HUD) | Score, time, lives, pause button/ESC | Pause, Game Over / Win | Done |
| 5 | Pause | Resume, Settings, Main Menu | Game Play, Settings, Main Menu | Done |
| 6 | Game Over / Win | Result, score, Restart, Main Menu | Game Play, Main Menu | Done |

## 8. Juice List
| # | Where | Effect | Trigger | DOTween | Status |
|---|---|---|---|---|---|
| 1 | Main Menu buttons | Punch scale | Button click | DOPunchScale | Done |
| 2 | Main Menu title | Breathing animation | Always (loop) | DOScale + Yoyo | Done |
| 3 | Splash logo | Scale up and fade in | Scene start | DOScale + DOFade | Done |
| 4 | Splash loading bar | Smooth fill animation | Scene start | DOFillAmount | Done |
| 5 | Splash logo | Punch effect | Loading complete | DOPunchScale | Done |
| 6 | Settings panel | Pop/fade in and out | Open/close Settings | DOScale + DOFade | Done |
| 7 | Buff notification | Fade in and out | Collect a power-up | DOFade | Done |
| 8 | Checkpoint | Colour change | Player touches checkpoint | Colour change | Done |
| 9 | Pause Menu | Panel appearance / animation | Press ESC | Panel activation / DOTween | Done |
| 10 | Course completion panel | Display completion screen | Player reaches finish | Panel activation | Done |

## 9. Playtest
- Tester: [Classmate name]
- What confused them: The colour schemes would mix and confuse them on where is a playable area.
- What they liked: Game simplicity, the timer challenge, and the fair skill needed to run the obstacle course.
- What I changed after the test: Colors, Music/Sound.

## 10. AI Use
ChatGPT was used to help with DOTween errors, faults in scripts, generation of some images, and to fix some issues like settings buttons not working in the pause menu.

## 11. Credits & Licences
| Asset | Source | Licence |
|---|---|---|
| DOTween (HOTween v2) | Demigiant - https://dotween.demigiant.com/ | DOTween License (free) |
| TextMesh Pro / LiberationSans (if used) | Unity Technologies | Unity package / SIL OFL |
| [Add any fonts/icons/sounds/images you used] | [link] | [licence] |
