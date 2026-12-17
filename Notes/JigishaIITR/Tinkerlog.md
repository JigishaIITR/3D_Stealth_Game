# Tinker Log – Jigisha Poonia

## Week 1

### Tools I used
- Audacity 4.0
- Unity
- GitHub
- Visual studio Community

### What I learned
- I learned and used Unity 6.3LTS for a practice project, then Unity 6.5 for The Silent Heist.Visual Studio Community (C# scripting). I also used GitHub,Audacity and Kenney wherever necessary.
- Learned basics about editor and that changes made during Play mode are thrown away when you stop
- Learned more about c# like Time.deltaTime, playoneshot, etc..
- Learned about audio in unity and that Spatial Blend 0 = 2D, 1 = 3D and that Audio Listener on the camera is the player's ears.
- Unity's built-in audio only pans left/right, so a sound in front and one behind sound the same

### What broke
- Web Build Support module failed to install repeatedly in Unity Hub (fixed later).
- Git LFS installer couldn't find Git, so installed Git for Windows (which includes Git LFS).
- Merging the mentor's code gave 4 conflicts on folder .meta files (both of us created Assets/_Project/Scenes, Scripts, Audio) → kept the mentor's versions.
- Initially NoiseDebugger tried to calculate the radius itself in Update() and call HandleNoise every frame.
- Put switch at the top of the class → 16 errors. Learned: switch/if/for must be inside a function and that the top of the class is only for variables.

### Decisions I made (and why)
- Logarithmic rolloff made distance easier to judge inside a room-sized space, because volume changes a lot over short distances.
- Random pitch should NOT be used on signal sounds (ping, chime, alert tones, camera beeps), because in this game pitch changes carry meaning (rising tone = guard noticing). Small random pitch is fine for footsteps and impacts so they don't sound robotic.

- Playtest findings :
1. Sprint/crouch change step speed, but both feet start overlapping and it sounds weird.
2. Volume change between stances takes a moment to be noticed.
3. Every step sounds the same.
4. Can't tell where a wall is by walking — only when you hit it.
5. Step sound keeps playing after you stop walking.
- Cause found: the footstep file is one 2.16 s recording containing 4 footsteps. Every "step" plays all 4 → overlap when sprinting, sound continues after stopping, variation hidden. Fix planned (Day 6): cut it into single-step clips.
- Idea : blind players need to hear walls before hitting them → possible extension: a "wall proximity" cue (like a car parking sensor).
- Idea : running into a wall while sprinting should be louder and heard further than walking or crouching into it. In the starter code the wall bump is always the same (radius 3 m, same volume).
- Idea : stance sounds stay instant so visually impaired players get immediate feedback; only the movement speed should change gradually (acceleration) — planned as a later improvement.
- Found: mentor's wall_bump.wav starts with ~0.15 s of silence and ends with ~1 s of silence → bump played late. Trimmed both ends . Bump still felt slightly late after trimming. Using wired headphones, so not a Bluetooth delay.
- Found: setting Unity's DSP Buffer Size to "Best latency" made the bump noticeably more immediate. Switched back to default for now because it's a project-wide setting.Mentor said I can use it in my own project
- Mentor pushed the same fix to the official repo — the long footstep recording replaced with 4 single-step clips, and wall_bump.wav trimmed.
- Built: first improvement to the mentor's PlayerController — wall bump noise radius and volume now depend on stance (crouch/walk/sprint), with 6 Inspector values under a "Wall bump" header.
- Built: cut the 4-step recording into 4 single-step clips in Audacity (normalized to -1 dB, mono, .ogg), assigned them to the player in my own scene.

1. (overlap when sprinting) fixed
2. (stance change lag) fixed
3. (every step sounds the same) fixed
4. (walls) not addressed yet.
5. (sound continuing after stopping) fixed

### Playtest notes
- Testers should use wired headphones for timing-sensitive cues — Bluetooth adds 0.1–0.3 s of delay to all sound