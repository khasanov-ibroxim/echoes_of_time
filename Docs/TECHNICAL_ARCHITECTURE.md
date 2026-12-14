# Technical Architecture

## 1. Technology

- Unity 6
- Universal Render Pipeline, Universal 2D template
- C#
- Unity Input System for mouse and touch
- Unity Localization package for English and Russian
- ScriptableObjects for authored chapter, level, and item definitions
- Local persistence for demo progress

Package versions should be selected and pinned in the Unity project after creating it with the chosen Unity 6 editor version. Avoid adding unnecessary third-party dependencies during the prototype.

## 2. Runtime layers

### Presentation
Main menu, HUD, hidden-object list, journal, inventory, settings, dialogs.

### Gameplay
Chapter flow, scene presentation, hidden-object interaction, hints, inventory, puzzles, chapter completion.

### Core
Bootstrap, scene transitions, save data, localization access, audio settings, platform abstraction.

### Platform services
Windows/Steam and Android build configuration. Ads and in-app purchases are not active in the free demo.

## 3. Proposed folder structure

```text
Assets/
  _Project/
    Art/
      Backgrounds/
      Characters/
      Objects/
      UI/
      Effects/
    Audio/
      Music/
      SFX/
    Data/
      Chapters/
      Levels/
      Items/
    Prefabs/
      UI/
      Gameplay/
    Scenes/
      Boot.unity
      MainMenu.unity
      Observatory.unity
      HiddenObject.unity
    Scripts/
      Core/
      Gameplay/
      HiddenObjects/
      Inventory/
      Save/
      Localization/
      Audio/
      Monetization/
      Platform/
      UI/
    Settings/
    Localization/
      English/
      Russian/
```

## 4. Core systems and responsibilities

- **GameBootstrap:** initialize services and load the first scene.
- **SceneFlowController:** transition between menu, story, and gameplay.
- **ChapterController:** track the current chapter and stage.
- **HiddenObjectController:** load object definitions and track found objects.
- **InputRouter:** normalize pointer input from mouse and touchscreen.
- **InventoryController:** hold items collected for puzzles.
- **PuzzleController:** validate puzzle interactions and signal completion.
- **JournalController:** display letters and story notes.
- **SaveService:** persist versioned local progress and settings.
- **LocalizationService:** resolve translated UI and content.
- **AudioService:** manage music, SFX, and volume settings.

Use small components with explicit dependencies. Avoid a single global manager that owns every system.

## 5. Data-driven hidden-object levels

Author levels as ScriptableObjects. A level definition should contain:
- Stable level ID
- Background sprite
- Object definitions
- Object names/localization keys
- Clickable regions or normalized object positions
- Required/optional status
- Completion requirements

Do not store scene coordinates as raw screen pixels. Store positions in normalized background space or use transforms anchored to the background so that different aspect ratios do not move targets.

## 6. Input and responsive layout

- Landscape orientation for the first demo.
- Reference UI resolution: 1920 x 1080.
- Canvas Scaler: Scale With Screen Size.
- Mouse click and touch tap map to one pointer-interaction abstraction.
- Mouse wheel and pinch gestures map to zoom.
- Drag gestures pan the scene.
- Keep interactive target sizes usable on phones.
- Test common 16:9 and taller mobile aspect ratios.

## 7. Save data

Persist only what the demo needs:
- Save schema version
- Language and audio settings
- Current chapter and stage
- Found object IDs per stage
- Puzzle completion flags
- Collected story notes

Use stable string IDs, not Unity instance IDs. Validate loaded data and handle missing or outdated save files safely.

## 8. Monetization boundary

The Chapter 1 demo is entirely free:
- No ads
- No in-app purchases
- No paid hints
- No paywalled story content

Later mobile releases may add optional rewarded hints, a one-time ad-removal purchase, and paid chapters. Keep provider SDK calls behind interfaces such as `IAdsService` and `IPurchaseService`. Do not integrate a provider SDK until the release scope, store accounts, privacy requirements, and age/audience rating are confirmed. Never grant rewards before the provider confirms a completed rewarded ad or purchase.

Steam builds remain ad-free. Mobile billing and Steam commerce are separate systems.

## 9. Build targets

### Windows / Steam
- Windows x86_64
- Windowed and fullscreen support
- No mobile ad SDK

### Android
- Android ARM64
- Landscape
- IL2CPP release build
- Android Build Support module installed
- Test on real devices with different screen sizes

Package identifier is provisional: `com.yourstudio.echoesoftime`. Replace it with a unique identifier owned by the developer before store submission.

## 10. Quality gates

Before calling the demo complete:
- No missing references or console errors in a clean launch
- All target objects can be tapped/clicked reliably
- UI remains usable across target aspect ratios
- English and Russian strings are present for all demo UI
- Save/load survives app restart
- No monetization prompts or external ad SDK in the demo
- Windows and Android builds pass a complete chapter playthrough
