# JungleRunner — Complete Game Setup Guide

Almost everything auto-wires itself at runtime (managers create themselves).
This guide covers the few things that MUST be done in the Unity editor.

---

## 1. One-time project settings (5 minutes)

### Tags (Project Settings > Tags and Layers)
- Add tag **Coin** (coins auto-tag themselves; magnet needs the tag to exist)
- Add tag **Water** (if you build river segments)
- You already have: Player, Obstacle

### Build Settings (File > Build Settings > Scenes In Build), in this order:
1. `Splash` (create below)
2. `MainMenu` (create below)
3. `SampleScene` (your gameplay scene)

> The game still works if you skip the new scenes — gameplay falls back
> gracefully. But for a real release, make them.

---

## 2. IMPORTANT — re-assign TrackSpawner prefabs

The new TrackSpawner uses a **Segment Catalogue** instead of the old
trap/slope fields, so those references were dropped. On your TrackSpawner:

- `Normal Segment Prefab` → TrackSegment
- `Pond Segment Prefab` → PondSegment
- `Segment Catalogue` → add entries:
  - label "Trap",  prefab TrapSegment,  baseWeight 0.15, minGap 5
  - label "Slope", prefab SlopeSegment, baseWeight 0.2,  minGap 6
  - (add Swamp/Cave/Bridge/Ruins/River segments here as you build them)

---

## 3. New scenes (15 minutes)

### Splash scene
1. File > New Scene, save as `Splash`
2. Empty GameObject → add **SplashScreen** component
3. Optional: Canvas with your logo + CanvasGroup, assign to `logoGroup`

### MainMenu scene
1. New Scene, save as `MainMenu`
2. Empty GameObject → add **MainMenu** + **CharacterManager** components
3. Canvas with:
   - Title/logo, **PLAY** button → `MainMenu.OnPlayButton`
   - Coins text (TMP) → assign to `coinsText`
   - Best score text → `bestScoreText`
   - Settings button → `OnSettingsButton`; panel with **SettingsPanel**
     component + Music/SFX/Vibration toggles wired to it
   - Optional: Characters button + panel with **CharacterSelectUI**
   - Optional: rate panel with Yes → `OnRateYesButton`, No → `OnRateNoButton`
4. In CharacterManager, list your characters (name + price). Character 0 is free.

### Gameplay scene (SampleScene) additions
1. On the **Player**: add **CharacterApplier** if you have multiple character
   models (assign each model child). CoinMagnet adds itself.
2. On your UI Canvas, build and assign to **UIManager**:
   - `coinsText` — run-coin counter (TMP)
   - `revivePanel` — "Continue?" panel with:
     - countdown text → `reviveCountdownText`
     - "Use coins" button → `OnReviveCoinsButton` (+ cost label → `reviveCostText`)
     - "Watch ad" button → `OnReviveAdButton`
     - "No thanks" button → `OnSkipReviveButton`
   - `settingsPanel` — same as menu (SettingsPanel component + toggles)
   - Optional on Game Over panel: `runCoinsText`, Home button → `OnHomeButton`
3. Delete any old **SegmentFog** components if you want the day/night cycle
   to fully own the sky (SkyCycler overrides fog color anyway).

Everything else (audio, particles, popups, tutorial, difficulty, sky cycle,
daily rewards, achievements) creates and runs itself.

---

## 4. What was fixed (bugs)

- **Game-freeze death** → cinematic slow-mo death sequence with shake/SFX
- **SegmentDarkness** left the world dark forever if the cave segment was
  recycled while you were inside → now restores + pauses SkyCycler
- **Coin tag crash** when the "Coin" tag didn't exist → safe now (but add the tag)
- **Per-frame allocations** removed: PowerUpManager list, CoinMagnet
  OverlapSphere, UIManager score strings
- **Revive-proofing**: obstacles cleared ahead, player repositioned to safe
  ground, brief invincibility

## 5. Testing checklist

- [ ] Play in editor: synthesized music + SFX audible
- [ ] Arrow keys: swoosh on lane change, jump/slide sounds
- [ ] Coins: "+5" popups, combo "x2, x3..." when collecting fast
- [ ] Pass close to an obstacle: "Close! +10"
- [ ] Die: slow-mo + shake + revive countdown → simulated ad revive works
- [ ] Run ~400m: sky starts shifting toward sunset
- [ ] First run shows swipe tutorial (delete PlayerPrefs to re-test:
      Edit > Clear All PlayerPrefs, or set forceShow on TutorialManager)

## 6. Going live

### AdMob (real ads)
1. Install Google Mobile Ads Unity plugin
2. Project Settings > Player > Scripting Define Symbols: add `GOOGLE_MOBILE_ADS`
3. Replace test IDs in AdsManager with your real ad unit IDs
4. Set your AdMob App ID in Assets > Google Mobile Ads > Settings

### Google Play Games (leaderboard/achievements)
1. Install play-games-plugin-for-unity, define symbol `GPGS`
2. Create leaderboard in Play Console, put its ID in LeaderboardManager

### Privacy policy
1. Edit `privacy-policy.html` (name, email, date placeholders)
2. Host free: GitHub Pages — make a public repo, upload, enable Pages
3. Put the URL in MainMenu's `privacyPolicyUrl` AND in your Play Console
   store listing

### Store assets you still need to make
- App icon: 512×512 PNG (set in Player Settings too)
- Feature graphic: 1024×500 PNG
- At least 2 phone screenshots (portrait, take from a device/emulator)
