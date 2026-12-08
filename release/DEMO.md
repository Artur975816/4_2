# Release Sprint recording plan

## Phone checks

Install the signed APK on two Android phones and enable internet access. On each phone, run through the menu and a level. Show at least 30 FPS during gameplay and take a short clip. On one phone, use Settings to switch to Kazakh and Russian, then reopen the app and show that the last language and level unlocks persisted.

Show the Google test banner in the menu. Collect all Level 1 coins and enter its portal to trigger the interstitial before Level 2. Lose all lives in a level, pick **+1 LIFE (TEST AD)**, finish the test ad, and show the restored life and checkpoint. A second interstitial can appear only after the three-minute interval.

Install the Profiler APK on a test device and connect it in **Window → Analysis → Profiler**. Capture the same batch of shots with **POOL OFF** and **POOL ON** and save both captures showing `GC Alloc` for `MossAndMoon.Shoot.New` and `MossAndMoon.Shoot.Pooled`. The FPS readout measures gameplay and is visible inside each level.

## Suggested 2–3 minute narration

- **0:00–0:30** — “This is Moss & Moon. The menu shows a Google sample banner. Here are English, Russian and Kazakh. When I close and reopen the game, my language and unlocked levels are still saved.”
- **0:30–1:15** — “The portal opens after I collect the coins. The test interstitial appears at the level transition. When I lose, I can watch a rewarded test ad. The reward adds one life after the SDK pays out, and I return to my checkpoint.”
- **1:15–1:45** — Show both phones and the two Profiler views. Say the actual FPS and GC Alloc values you recorded.
- **1:45–2:25** — “GameManager handles scene transitions and checkpoint recovery. ReleaseAds handles test ads, cooldown and reward callbacks. ReleaseLanguage finds the translated labels and SaveSystem stores the language and progress. Shooter1 gets a Bullet from the pool. On impact or timeout the Bullet returns to the pool for reuse.”
