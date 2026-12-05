# Prompt: Fix Fog, Smooth Transitions, Day/Night Cycle & Climate for JungleRunner

## Project Overview

This is a Unity endless runner game (C#, URP). The player runs forward on 30m-long track segments that are pooled and recycled. Segments spawn ahead and despawn behind the player. There are two main segment types: normal (dirt path) and pond (water). The track is ~6m wide with jungle scenery (trees, plants) on both sides.

**Working directory:** `C:\Users\MSI\JungleRunner`
**All scripts are in:** `Assets/Scenes/*.cs`

---

## PROBLEM 1: Fog is covering the track (MUST FIX)

### Current broken state
The fog system has two layers that are BOTH bleeding onto the track and making it unplayable:

1. **Unity's global `RenderSettings` fog** — currently set to `FogMode.ExponentialSquared` with density `0.004f` in `SkyCycler.cs:43`. Even at 0.004 this fogs nearby objects including the track surface and obstacles. The camera background color is also being set to the fog color (`SkyCycler.cs:60-61`).

2. **Particle-based `GroundFog.cs`** — attached to every segment by `TrackSpawner.cs:243-249` (`EnsureGroundFog` method). Has three particle systems per segment:
   - `leftFog` — side fog at X offset -7, width 16m (bleeds onto track)
   - `rightFog` — side fog at X offset +7, width 16m (bleeds onto track)
   - `horizonFog` — massive 30m-wide particle wall at Z+28 ahead, alpha 0.25 (covers everything ahead including the track)

### What needs to change

**Goal:** Fog should ONLY be visible inside the jungle on both sides of the track. The track surface, obstacles, coins, and the player must be completely clear and visible at all times. The fog should create a sense of dense jungle atmosphere at the edges without affecting gameplay visibility.

**Global Unity fog (`SkyCycler.cs`):**
- Either disable `RenderSettings.fog` entirely OR keep it at an extremely low density (like 0.001f) so it only affects objects very far away
- The camera `backgroundColor` sync with fog color (line 60-61) is fine — keep that for the gap-prevention fix

**Particle fog (`GroundFog.cs`) — rewrite this file:**
- **Remove horizon fog entirely** — it covers the track ahead and blocks gameplay
- **Side fog must NOT overlap the track** — the track is ~6m wide (±3m from center). Side fog particles must be positioned and sized so they stay outside the track boundaries. Use these constraints:
  - Side fog X offset should be at least 10m from center (not 7)
  - Side fog width (the box shape X scale) should spread AWAY from the track, not toward it
  - Consider using the particle shape's `position` to offset the emission zone outward
  - Particle size should be moderate (4-6 units) so individual particles don't drift over the track
- The fog should look like **mist weaving through the jungle trees**, sitting at ground level to mid-canopy height (~0 to 4m)
- Use the procedural soft-circle texture (the `GetSoftCircle()` method already generates one — keep it)
- Fewer particles with longer lifetime for a smooth, natural look (not a dense wall)
- Color must still sync with `RenderSettings.fogColor` for day/night matching

**`SegmentFog.cs`** — currently sets `RenderSettings.fogDensity`. If global fog is disabled, this file can be simplified or removed. If kept, density must be very low.

**`SegmentDarkness.cs`** — handles cave segments. If global fog is disabled, update this to not set `fogDensity`. It should only change ambient light and fog color for atmosphere in caves.

---

## PROBLEM 2: Smooth segment transitions

### Current state
Segments are spawned with a 0.3m Z overlap (`TrackSpawner.cs:217`, `segmentOverlap = 0.3f`) to prevent gap flicker. The camera is set to `SolidColor` with a dirt-brown background (`TrackSpawner.cs:74-75`) as a fallback. Pool segments render one frame at y=-500 for shader pre-warming (`TrackSpawner.cs:113`, `DeactivateNextFrame` coroutine at line 118-125).

`SegmentTransition.cs` toggles start/end wall GameObjects on type changes (normal↔pond).

### What needs to change

- The transition between segments should be visually seamless — no visible seam, pop-in, or color flash
- When segment TYPE changes (normal → pond or pond → normal), there should be a smooth visual blend, not an abrupt wall
- Consider: material color lerping at segment boundaries, or a short crossfade zone
- The segment overlap approach is fine but may need a larger value if gaps are still visible
- Shader pre-warming should stay (it prevents first-appearance stutter on mobile)

---

## PROBLEM 3: Day/Night cycle and climate changes

### Current state
`SkyCycler.cs` already implements a 4-phase day/night cycle driven by player Z position:
- **Day** → **Sunset** → **Night** → **Dawn**, repeating every 1600m
- Uses `smoothstep` interpolation between phases
- Lerps: fog color, ambient light color, sun (directional light) color and intensity
- Camera background tracks fog color
- Pauses during cave segments (`SegmentDarkness.PlayerInCave`)

### What needs to change

**Enhance the day/night cycle to feel more dramatic and immersive:**

1. **Sun rotation** — The directional light should rotate during the cycle. During day it should be overhead/slightly forward. At sunset it should be low on the horizon (warm side light). At night, dim moonlight from above. At dawn, low angle from the opposite side. Rotate `sun.transform` in the Update loop alongside color/intensity lerps.

2. **Skybox or sky color transitions** — Currently the camera uses `SolidColor` clear mode. Consider:
   - Option A: Keep SolidColor but make `backgroundColor` more dramatic (deep blue at night, warm orange at sunset, pale blue at day)
   - Option B: Use a procedural gradient skybox that shifts colors (more complex but better looking)
   - The current approach of matching `backgroundColor` to fog color works but the fog colors themselves should be more vivid

3. **Phase colors should be more dramatic** — Current defaults at `SkyCycler.cs:70-74`:
   ```
   Day:    fog(0.75, 0.85, 0.90)  ambient(0.55, 0.57, 0.55)  sun(1.0, 0.98, 0.92) intensity 1.15
   Sunset: fog(0.95, 0.65, 0.45)  ambient(0.50, 0.38, 0.32)  sun(1.0, 0.60, 0.35) intensity 0.9
   Night:  fog(0.08, 0.10, 0.18)  ambient(0.16, 0.18, 0.26)  sun(0.45, 0.50, 0.75) intensity 0.35
   Dawn:   fog(0.80, 0.70, 0.75)  ambient(0.42, 0.40, 0.44)  sun(1.0, 0.80, 0.60) intensity 0.8
   ```
   These are OK but could be richer. Night should be darker and bluer. Sunset should glow more. Dawn should have pink/purple tones.

4. **Climate/weather variation** — Add weather states that layer on top of the day/night cycle:
   - **Rain** — Particle system of falling rain drops near the player (similar to how `AmbienceManager.cs` does falling leaves at `Assets/Scenes/AmbienceManager.cs:49-86`). Darken ambient light slightly, increase fog density. Add rain sound if `AudioManager` supports it.
   - **Clear/Sunny** — Default state, brighter ambient
   - **Overcast** — Flatten sun intensity, grey-shift fog color, more uniform ambient
   - Weather should change gradually over distance (like the day/night cycle) or randomly trigger with smooth fade-in/fade-out
   - Weather particles should follow the player (like falling leaves do in `AmbienceManager.cs:45-46`)

5. **Side fog should react to time of day** — The jungle fog (`GroundFog.cs`) already syncs color with `RenderSettings.fogColor`. But it should also adjust:
   - **Night**: slightly more visible fog (higher alpha), gives a spooky jungle feel
   - **Sunset/Dawn**: warm-tinted fog
   - **Rain**: denser fog on the sides

---

## Key files to modify

| File | What to do |
|------|-----------|
| `Assets/Scenes/GroundFog.cs` | **Rewrite** — remove horizon fog, constrain side fog to stay off the track, adjust particles to be smoother |
| `Assets/Scenes/SkyCycler.cs` | **Enhance** — add sun rotation, make phase colors more dramatic, add weather system, reduce/disable global RenderSettings fog |
| `Assets/Scenes/SegmentFog.cs` | **Simplify** — if global fog is disabled, remove density setting |
| `Assets/Scenes/SegmentDarkness.cs` | **Update** — match changes to fog system |
| `Assets/Scenes/TrackSpawner.cs` | **Minor** — `EnsureGroundFog` method at line 243-249 may need parameter updates |
| `Assets/Scenes/SegmentTransition.cs` | **Enhance** — smoother visual blending between segment types |
| `Assets/Scenes/AmbienceManager.cs` | **Enhance** — could add rain/weather particles here, or create a new WeatherManager |

## Constraints

- **No prefabs or external textures** — all visual effects must be built in code (particle systems, procedural textures, materials). This is the project pattern — see `EffectsManager.cs` and `AmbienceManager.cs` for examples.
- **URP (Universal Render Pipeline)** — shaders should use `Universal Render Pipeline/Particles/Unlit` with fallback to `Particles/Standard Unlit` then `Sprites/Default`
- **Mobile performance** — this runs on mobile. Keep particle counts reasonable. Use `Local` simulation space for segment-attached particles. Pool/reuse systems.
- **Object pooling** — segments are pooled by `TrackSpawner.cs`. Components on segments get `OnEnable`/`OnDisable` called when pooled. `GroundFog.cs` already handles this pattern (see `OnEnable`/`OnDisable`).
- **Unity serialization gotcha** — changing default field values in code does NOT override already-serialized values in prefabs. If you change a default, also add an `Awake()` override to force the value at runtime (see `Assets/Scenes/SegmentObstacles.cs` for an example of this pattern).
- **Track width** — the playable track is approximately 6 meters wide (3 lanes), centered at X=0. Fog particles must not appear within X range of -4 to +4 to keep the track clear.

## Testing checklist

After making changes, verify:
- [ ] Track surface is fully visible and clear — no fog on the running path
- [ ] Obstacles (DeadTree, Rock prefabs) are clearly visible from a reasonable distance
- [ ] Coins are visible and collectible
- [ ] Fog is visible in the jungle on both sides, creating atmosphere
- [ ] Day → Sunset → Night → Dawn transitions are smooth and visually dramatic
- [ ] No flickering or popping when segments spawn/despawn
- [ ] Normal ↔ Pond segment transitions are smooth
- [ ] Weather effects (if added) don't obscure gameplay
- [ ] Performance is acceptable on mobile (no frame drops from too many particles)
- [ ] Cave segments (`SegmentDarkness`) still work correctly with the new fog system
