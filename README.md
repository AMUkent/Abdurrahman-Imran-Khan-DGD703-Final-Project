Run It

Parkour and running game.

Name: Abdurrahman Mohammed Uthman Imran Khan

Student No: 2504040020

GitHub: AMUkent

Unity version: 6000.4.1f1

Figma board: https://www.figma.com/design/lE0boKWDOGWuEJyloU8eOn/Run-It?node-id=2-12&t=g2JbPoBAtMRsDWaj-1

1.Concept

Players run an obstacle course using skills like jump, double jump, dash and speed up to complete levels. Players also can collect boxes that have unique buffs and abilities that make runs easier. Each run has its own challenge, time limit (reach finishing point before timer ends), timed run ( reach finishing point as fast as possible to receive most points), collect target number of stars before reaching finishing point.

2.Core Mechanic

The Player: Moves left/right/jumps and collects boxes each run

Win when: Reaches finishing point while meeting requirements

Lose when: Fail to meet requirements while reaching finishing point or run out of lives.

3.Controles

Key/Input | Action |

A/D/Space/Shift | Move left/right/jump/dash |

ESC | Pause |

4.UI Vision

The UI should feel intense as players have pressure to complete a run while trying to meet a requirement

Inspiration from Games

-Vector: The intense feeling when running through the environment while sticking to a time factor, fluid parkour movement, running and sliding.

-Neon White: Fast pace feeling when playing and unlocking new abilities each run.

-Hollow Knight and Dead Cells: The Rouge-Style gameplay with the feel of combat to intensify the run, however there's no combat in Run It, as well as the use of abilities.

The UI gives the player a sense of direction, players can tell where they must go each run, players will also be able to tell they have something on the line with each run, such as timer and lives.

5.Style Guide

Font(s): Inter Bold/Regular (Titles and UI), IBM Plex Mono Medium (Timing and Stats)

Colours: #101216 #1C2128 (Surfaces), #FF723E (Signals, action and route cues)

Button Style: Rounded, Filled Primary, Outlined Secondary, 

Reference Resolution:

6.Project Structure

Assets/

  Scenes/
    Splash.unity
    MainMenu.unity
    Game.unity
    
  Scripts/
  
  Art/UI/
  
  Fonts/
  
  Prefabs/
  
  Audio/

  7.Screen List

#| Screen | What's on it | Goes to | Status |

1| Splash | Logo, loading bar | Main Menu (auto) | Done |

2| Main Menu | Title, PLay, Settings, Quit |Game, Settings | Done |

3| Settings | Volume slider, music toggle, quality dropdown, Back | Main Menu | Done |

4| Game HUD | Score, time, lives, Pause Button | Pause, Game Over | In Unity |

5| Pause | Resume, Settings, Main Menu | Game, Settings, Main Menu | Done |

6| Game Over/ Win | Result, score, Restart, Main Menu | Game, Main Menu | In Unity |

8.Juice List

| # | Where | Effect | Trigger | DOTween | Status |

| 1 | Main Menu buttons | Punch scale | Button click | DOPunchScale | Done |

| 2 | Main Menu title |	Breathing animation |	Always (loop) |	DOScale + Yoyo | Done |

| 3 | Splash logo |	Scale up and fade in | Scene start |	DOScale + DOFade |	Done

| 4 | Splash loading bar |	Smooth fill animation	| Scene start |	DOFillAmount |	Done |

| 5 | Splash logo |	Punch effect |	Loading complete |	DOPunchScale |	Done |

| 6 | Settings panel |	Pop/fade in and out	| Open/close Settings |	DOScale + DOFade |	Done |

| 7 |	Buff notification |	Fade in and out |	Collect a power-up |	DOFade |	Done |

| 8	| Checkpoint |	Colour change |	Player touches checkpoint |	Colour change |	Done |

| 9 |	Pause Menu |	Panel appearance |	Press ESC |	Panel activation |	Done |

| 10 |	Course completion panel |	Display completion screen |	Player reaches finish |	Panel activation |	Done |

9.Playtest

- Tester:
  
- What confused them: The colour schemes would mix and confuse them on where is a playable area.
  
- What they liked: Game Simplicity, The timer challenge and the fair skill to run the obstacle course.

- What I changed after the test: Colors, Music/Sound.

  10. AI Use

 ChatGPT was used to help me with DOTween errors, faults in my scripts, generation of some images, and to fix some things like settings buttons not working in pause menu.

 11. Credits and Licences


