# Sound-pass decisions

- I asked AI to finish the Assignment 12 sound pass and document where the audio came from.
- The first implementation supported a mixer in code but left the asset and routing unassigned. We added Moon Garden and split snapshot attenuation from the saved slider gain.
- Restarting while the music was fading could restart the incoming track. I kept a dedicated source for each track and made scene reloads reuse the selected one.
- The boss originally had a phase-change cue but no warning for each shot. I added a timed warning and separate impact feedback for the shockwave.
