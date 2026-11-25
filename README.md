# Moss & Moon — mobile 2D platformer

Open the project with Unity 6000.3.25f1 and run `MainMenu`.

## Controls

- PC: A/D or ←/→ to move; Space/W/↑ to jump; X or left mouse button to fire; Escape to pause.
- Phone: drag the large movement stick, tap JUMP or FIRE, and use the top-right pause button.

The touch HUD uses `GameHUD/SafeArea`. The `SafeArea` component keeps the controls away from notches and rounded screen corners.

## Scene flow

`MainMenu` → `LevelSelect` → `Level1` → `Level2` → `Level3`. Each gameplay scene has its own Player object, HUD and level objects. Coins are counted separately per level; the exit only works after all coins in that scene are collected. Defeating the Level 3 boss opens the win flow and returns to level selection.

## Audio

`MoonGarden.mixer` has Master, Music and SFX groups. The Music Volume subgroup receives the music sources and applies the saved slider setting. Its parent Music group applies the `Paused` snapshot at −6 dB with a 1.2 kHz Lowpass. `AudioManager` uses `20 * log10(volume)` for both sliders and crossfades between two persistent music sources. Reloading a level leaves the selected track playing.

| In-project asset | Source | License |
| --- | --- | --- |
| `BGM_Menu.ogg` | [Menu Music by wipics](https://opengameart.org/content/menu-music-1) | CC0 |
| `BGM_Platformer.mp3` | [Tower Defense Theme by DST](https://opengameart.org/content/tower-defense-theme) | CC0 |
| `SFX_Jump.ogg`, `SFX_Hurt.ogg`, `SFX_Pickup.ogg`, `SFX_Shot.ogg`, `SFX_Explosion.ogg`, `SFX_Victory.ogg` | Existing Kenney effects catalogued in `AudioCredits.txt`. The original filename and exact pack mapping were not recorded. Source packs are [Sci-fi Sounds](https://kenney.nl/assets/sci-fi-sounds), [Impact Sounds](https://kenney.nl/assets/impact-sounds), [Interface Sounds](https://kenney.nl/assets/interface-sounds), and [Music Jingles](https://kenney.nl/assets/music-jingles). | CC0 1.0, with pack licenses in `Assets/Resources/Audio` |
| `SFX_WindUp.wav`, `SFX_Death.wav`, `SFX_UIClick.wav`, `SFX_Lose.wav`, `SFX_BossPhaseTwo.wav`, `SFX_BossDefeat.wav` | Original synthesized effects made for this project | Original project assets |

In the Audio Mixer window, select MoonGarden and show Master, Music, Music Volume, SFX and the Paused snapshot. In Play Mode, start at MainMenu, open Level1, pause and resume, then move both sliders in Settings. Close and reopen the game to check both saved values.

## Important authoring rule

`Player`, bosses, platforms and coins are saved in the level scenes. The bootstrap sets up services and supplies touch HUD controls where they are missing.

## Before Android build

Open the project through Unity Hub. Select Android in Build Profiles, keep the landscape orientation and build the APK.
