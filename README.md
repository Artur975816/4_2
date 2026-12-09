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
| `SFX_Hurt.ogg`, `SFX_Pickup.ogg`, `SFX_Shot.ogg`, `SFX_Explosion.ogg`, `SFX_Victory.ogg` | Existing Kenney effects catalogued in `AudioCredits.txt`. The original filename and exact pack mapping were not recorded. Source packs are [Sci-fi Sounds](https://kenney.nl/assets/sci-fi-sounds), [Impact Sounds](https://kenney.nl/assets/impact-sounds), [Interface Sounds](https://kenney.nl/assets/interface-sounds), and [Music Jingles](https://kenney.nl/assets/music-jingles). | CC0 1.0, with pack licenses in `Assets/Resources/Audio` |
| `SFX_Jump.wav`, `SFX_WindUp.wav`, `SFX_Death.wav`, `SFX_UIClick.wav`, `SFX_Lose.wav`, `SFX_BossPhaseTwo.wav`, `SFX_BossDefeat.wav` | Original synthesized effects made for this project | Original project assets |

In the Audio Mixer window, select MoonGarden and show Master, Music, Music Volume, SFX and the Paused snapshot. In Play Mode, start at MainMenu, open Level1, pause and resume, then move both sliders in Settings. Close and reopen the game to check both saved values.

## Important authoring rule

`Player`, bosses, platforms and coins are saved in the level scenes. The bootstrap sets up services and supplies touch HUD controls where they are missing.

## Before Android build

Open the project through Unity Hub. Select Android in Build Profiles, keep the landscape orientation and build the APK.

## Assignment 13 — Juice Pass

Use the **FX ON/OFF** button in the bottom center of a level (or press **F8** in the editor). The FPS counter uses unscaled time. FX OFF disables the visual bursts, hit flash, post-processing, shake and hit stop. It keeps the same levels, gameplay rules and audio.

| Event | How to show it |
| --- | --- |
| Hit | Shoot a regular enemy or the boss. A hit creates a brief flash and sparks. Boss hits, fatal hits and player damage also shake the camera and freeze gameplay for about 0.05 seconds. |
| Pickup | Walk into a coin. |
| Death | Defeat an enemy or lose a life. |
| Landing | Jump and land on a platform. |
| Win | Collect the required coins and enter the exit or defeat both phases of the boss. |

### Script map

- Gameplay events come from `Coin`, `PlayerMovement`, `Health`, `Enemy`, `BossController` and `GameManager`.
- `JuicePass` plays the pooled bursts, applies the URP Volume, controls camera shake and displays the FPS counter and FX toggle.
- `JuiceHitFlash` briefly uses the shared `JuiceHitFlash.shadergraph` material. The graph samples only the sprite's alpha and uses a warm white color for the silhouette.
- `GameManager` applies the time scale from pause, win/lose and hit-stop state. This keeps the hit-stop timer from resuming a paused game.

### Evidence for submission

1. Build from **Tools → Moon Garden → Build Juice Pass APK**. Use **Build Juice Pass Profiler APK** for the Development Build that can connect to the Unity Profiler.
2. On your Android phone, enable FX and take a screenshot during play once the counter reads at least 30 FPS. In **Window → Analysis → Profiler**, select the connected device and capture a busy interval with several effects.
3. Record the same Level 1 jump, landing and coin pickup twice with the same starting position. Restart between takes and switch from FX OFF to FX ON. Put the two moments side by side. In the 2–3 minute English MP4, show all five events, the graph and the script map, with your own voice.

## Assignment 14–15 — Release Sprint

- **Ads:** `ReleaseAds` initializes Google's Mobile Ads Unity SDK with sample ad units. It keeps a banner in menus, can show an interstitial when `GameManager` advances to the next level, and waits at least 180 seconds between interstitial attempts. The loss screen restores a life at the checkpoint after the SDK reward callback, once per run of the scene. Test with internet access on Android. The policy is available in Settings and [online](https://github.com/Artur975816/4_2/blob/36/release/PRIVACY.md).
- **Languages:** choose English, Русский, or Қазақша in Settings. `ReleaseLanguage` applies the translations and `SaveSystem` stores the choice locally. The bundled Liberation Sans font is covered by the SIL Open Font License in `ReleaseSans-OFL.txt`.
- **Pooling:** `Shooter1` checks out a prewarmed `Bullet`; each bullet returns on impact or after three seconds. The [editor capture](release/PROFILER.md) measured 320 B GC Alloc per newly created projectile and 0 B per reused projectile. In a Development Build, use **POOL ON/OFF** and compare the same markers in Unity Profiler on Android. F7 also toggles the pool in the editor.
- **Android:** release version 1.1.4 (code 6), IL2CPP and ARM64. Close the project in Unity and run `./release/Build-ReleaseSprint.ps1` on Windows. The script creates or reuses the private coursework key alongside the project folder and protects its password with Windows DPAPI for the current Windows account. Keep both signing files for future builds. Unity writes the AAB and two APKs to `Builds/`. This coursework build skips the optional Google Play dependency report.
- **Submission APK:** `MossAndMoon-ReleaseSprint-1.1.4.apk` is the universal APK generated by Bundletool from the signed AAB and re-signed with the coursework key. The Android launcher uses the existing project label `Artur123123`.
- **Ad checks:** Play Mode uses Google's editor previews. On Android, check the internet connection and open **Settings → Ad status** to see the SDK responses. A banner belongs in the menu, an interstitial can show on the portal transition, and a rewarded ad is offered after the last life.
- **Store:** [listing copy](release/STORE_LISTING.md), [Play listing PDF](release/store/MossAndMoon-StoreListing.pdf), icon, feature graphic and gameplay screenshots are in `release/`. The [localized Settings captures](release/localization) show all three languages in Play Mode.

See [the recording plan](release/DEMO.md) for proof to capture on Android and an English script map.
