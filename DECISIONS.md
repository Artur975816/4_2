# Sound-pass decisions

- I asked AI to finish the Assignment 12 sound pass and document where the audio came from.
- The first implementation supported a mixer in code but left the asset and routing unassigned. We added Moon Garden and split snapshot attenuation from the saved slider gain.
- Restarting while the music was fading could restart the incoming track. I kept a dedicated source for each track and made scene reloads reuse the selected one.
- The boss originally had a phase-change cue but no warning for each shot. I added a timed warning and separate impact feedback for the shockwave.

## Week 13 — Juice Pass

- 2026-12-03 — I asked Codex to add short visual feedback to hits, pickups, deaths, landings and wins in the existing levels.
- 2026-12-03 — The first sketch put the win burst behind the result panel. The panel now appears 0.45 seconds later so the burst can be seen.
- 2026-12-03 — Hit stop now uses an unscaled timer, and GameManager decides when gameplay resumes. This keeps the game paused if the pause menu is opened during a hit.
- 2026-12-03 — We retained one shared hit-flash material and a pool of eight small emitters to limit allocations. Android performance still needs a measurement on the phone.

## Weeks 14–15 — Release Sprint

- 2026-12-09 — Asked Codex to prepare the ads, Android packages, pooling, and store materials for the existing game.
- 2026-12-09 — Kept Google's sample IDs and separated the reward callback from the ad-close callback. Leaving the ad early must leave the game-over state unchanged.
- 2026-12-09 — Added pooled and baseline Profiler markers. Unity Play Mode reported 320 B per newly created shot and 0 B per reused shot. The Android FPS check still needs two phones.
- 2026-12-09 — Kept a local three-language table and verified that Liberation Sans contains the Kazakh alphabet used in the UI.
