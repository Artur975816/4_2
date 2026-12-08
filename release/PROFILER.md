# Projectile pooling · Unity Profiler

Captured in Unity 6000.3.25f1 Play Mode, in Level 1. Both settings fired the same player projectile. The report includes the shots retained by the Profiler history.

| CPU Usage marker | Shots in capture | GC Alloc per shot | Total GC Alloc |
| --- | ---: | ---: | ---: |
| `MossAndMoon.Shoot.New` | 8 | 320 B | 2,560 B |
| `MossAndMoon.Shoot.Pooled` | 25 | 0 B | 0 B |

The CPU sample covers projectile checkout or creation and setup. It excludes unrelated allocations elsewhere in the frame and the scene's initial pool warm-up. [CSV exported from the Unity capture](projectiles.csv).

The editor measurement records managed allocations. The 30+ FPS requirement and Android playback still need video from two physical phones.
