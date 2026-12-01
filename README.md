# Iver's Tales

[![CI](https://github.com/miguelrg14/Ivers-Tales/actions/workflows/ci.yml/badge.svg)](https://github.com/miguelrg14/Ivers-Tales/actions/workflows/ci.yml)
![Unity](https://img.shields.io/badge/Unity-2022.3_LTS-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-9.0-239120?logo=csharp)
![Platform](https://img.shields.io/badge/platform-Windows%20%7C%20WebGL-blue)

**3D dungeon crawler made in Unity by a team of 7 students at UDIT (Madrid), 2023–2024.**
You play Iver, a small robot cat sent into the gothic kingdom of Diance to recover a
gem for her owner, using a hammer, a dash and three elemental spells to solve puzzles
and defeat enemies and bosses.

- ▶️ **Play in the browser:** <https://miguelrg14.github.io/Ivers-Tales/> (WebGL, desktop browser with keyboard and mouse)
- 💾 **Windows build:** [Releases](https://github.com/miguelrg14/Ivers-Tales/releases) · [itch.io](https://iguanago.itch.io/ivers-tales)
- 🎬 **Trailers:** see below · [original trailer](https://www.youtube.com/watch?v=PyGUNLEBmyA)

### Trailers

| | |
|---|---|
| [![Iver's Tales trailer](https://img.youtube.com/vi/tyXA4DVSutY/hqdefault.jpg)](https://www.youtube.com/watch?v=tyXA4DVSutY) | [![Iver's Tales trailer](https://img.youtube.com/vi/MaFjHQh38OQ/hqdefault.jpg)](https://www.youtube.com/watch?v=MaFjHQh38OQ) |
| ▶️ [Watch on YouTube](https://www.youtube.com/watch?v=tyXA4DVSutY) | ▶️ [Watch on YouTube](https://www.youtube.com/watch?v=MaFjHQh38OQ) |

### Screenshots

| | |
|---|---|
| ![Boss fight](docs/images/boss-fight.jpg) | ![Library room](docs/images/library-room.jpg) |
| ![Main menu](docs/images/main-menu.jpg) | ![HUD](docs/images/hud.png) |

---

## My role

I was the team's **producer** and **lead of sound and UI**
(Miguel Rodríguez Gallego).

**Production**
- Set up and ran project management: Notion first, then a sprint/task spreadsheet with
  estimated vs. actual hours for every task and team member
  (17 sprints, ~1,600 logged hours – see the [production plan](docs/production/production-plan.md)).
- Organised weekly check-ins, alpha and beta milestones, presentations and the
  playtests with online feedback forms; published the beta on itch.io.
- Researched 61 publishers and contacted 10 of them with personalised cover letters
  ([publisher outreach](docs/production/publisher-outreach.md)).
- Business documents for the studio: [elevator pitch](docs/business/elevator-pitch.md),
  [business plan](docs/business/business-plan.md),
  [mission and values](docs/business/mission-vision-values.md),
  [Business Model Canvas](docs/business/business-model-canvas.png).
- The game was shown at **PS Talents** and **Match In Games 2024**.

**Programming (UI and audio)**
- Menus and in-game UI flow: main menu, pause menu, intro screens, options menu
  (graphics, controls and audio tabs) – [`Code/Scripts/UI`](IversTales/Assets/Code/Scripts/UI).
- Audio: sound-effect manager, audio mixers and volume settings –
  [`Code/Scripts/Audio`](IversTales/Assets/Code/Scripts/Audio).
- "See-through walls" camera system, together with Lucas –
  [`ObjectFader`](IversTales/Assets/Code/Scripts/Cam/ObjectFader.cs).
- Placeholder music and sound effects used during development.

## Team

| Member | Role |
|---|---|
| Miguel Rodríguez | Producer, lead sound & UI |
| Iago López | Lead game design & programming (player, abilities, level design) |
| Lucas García | AI programming (enemies, bosses, behaviour trees) |
| Ariel Díaz | Lead artist (characters, animation), narrative |
| Alicia Díaz | Environment artist |
| Paloma Diosdado | 2D concept art & narrative (external support) |
| Celia Rodríguez | Marketing |
| Maya | UI art |
| NeoMedia Music | Music and sound effects (external) |

## Gameplay

| Action | Keyboard & mouse | Gamepad |
|---|---|---|
| Move | WASD / arrow keys | Left stick |
| Hammer attack | Right mouse button | B |
| Dash | Left mouse button | A |
| Select spell (light / fire / wind) | 1 / 2 / 3 | – |
| Cast spell | V | Y |
| Pause menu | Esc | Start |

- **Light** reveals hidden platforms and lights the torches in the level 2 boss fight.
- **Fire** shoots a fireball at distant enemies (unlocked during the game).
- **Wind** pushes heavy boxes.

The demo has a main menu, two levels with their bosses and a credits screen.

## Repository structure

| Path | Contents |
|---|---|
| [`IversTales/`](IversTales) | Unity 2022.3 project (built-in render pipeline) |
| [`IversTales/Assets/Code`](IversTales/Assets/Code) | Game code (C#): AI, audio, camera, interactive objects, player, UI, VFX; AI Tree behaviour trees; input actions |
| [`IversTales/Assets/Level/Scenes`](IversTales/Assets/Level/Scenes) | Scenes: `Miguel_UI/MainMenu New UI` (main menu), `TestingLevel` (level 1), `Level3Testing` (level 2), `Miguel_UI/Credits` |
| [`IversTales/Assets/Tests`](IversTales/Assets/Tests) | Unity Test Framework suites (edit mode and play mode) |
| [`IversTales/Assets/ExternalPackages`](IversTales/Assets/ExternalPackages) | Third-party packages (see [Licence](#licence)) |
| [`e2e/`](e2e) | Playwright test that plays the WebGL build in a headless browser |
| [`.github/workflows/`](.github/workflows) | CI, GitHub Pages deployment and tagged releases |
| [`docs/`](docs) | Production and business documentation |
| [`source-assets/`](source-assets) | Source files that are not imported by Unity (FL Studio project for a social media post) |

## Running the project

### Play
Play it in the browser at <https://miguelrg14.github.io/Ivers-Tales/>, or download the
Windows build (or the WebGL build to host yourself) from the
[Releases](https://github.com/miguelrg14/Ivers-Tales/releases) page or
[itch.io](https://iguanago.itch.io/ivers-tales).

### Open in Unity
1. Clone the repository (no Git LFS needed):
   ```bash
   git clone https://github.com/miguelrg14/Ivers-Tales.git
   ```
2. Open the `IversTales` folder with **Unity 2022.3.11f1**.
3. Open `Assets/Level/Scenes/Miguel_UI/MainMenu New UI.unity` and press Play.

### Run the tests
Unity tests: *Window → General → Test Runner*, then run the **EditMode** and
**PlayMode** suites.

Browser test (Node 20): build WebGL from Unity into `e2e/site`, then
```bash
cd e2e
npm ci
npx playwright install chromium
npx playwright test
```

## Tests

| Suite | Location | What it checks |
|---|---|---|
| Edit mode (Unity) | `Assets/Tests/EditMode` | Build settings contain the four game scenes in order, the scene files exist and no scene has missing scripts |
| Play mode (Unity) | `Assets/Tests/PlayMode` | Every scene of the build loads and runs for three seconds without errors; the Play button loads the first level; the scene-ready message used by the browser test is logged; the Quit button that the browser build hides is found |
| Browser (Playwright) | `e2e/tests/smoke.spec.js` | The WebGL build loads in headless Chromium, renders the main menu, starts and renders the first level, and logs no errors |

## WebGL build notes

- Two small runtime scripts in [`Code/Scripts/Platform`](IversTales/Assets/Code/Scripts/Platform)
  support the web version: `SceneReadyLogger` logs `[IversTales] Scene ready: <scene>` when
  a scene is running (the tests wait for it) and `BrowserBuildAdjustments` hides the
  Quit buttons, which do nothing in a browser tab.
- The build is gzip-compressed with *decompression fallback*, because GitHub Pages does
  not send `Content-Encoding` headers for Unity's `.gz` files.

## Continuous integration

- **CI** (`.github/workflows/ci.yml`) – on every push: runs the Unity edit mode and
  play mode tests with [GameCI](https://game-ci.com), builds WebGL, plays the build in
  headless Chromium (screenshots are uploaded as the `e2e-screenshots` artifact) and,
  on `main`, deploys it to GitHub Pages.
- **Release** (`.github/workflows/release.yml`) – pushing a tag such as `v1.1.0` builds
  the Windows and WebGL players and publishes both as zip files in a GitHub release.

The Unity jobs need three repository secrets: `UNITY_LICENSE`, `UNITY_EMAIL` and
`UNITY_PASSWORD` (see the [GameCI activation guide](https://game-ci.com/docs/github/activation)).
The Unity `Library` folder is cached between runs.

## Licence

© 2023-2024 IguanaGo Studios. All rights reserved – see [LICENSE](LICENSE). This
is a student team project published as a portfolio.

Third-party assets keep their own licences: UnityHFSM (MIT), ExLib (Apache 2.0),
AI Tree and Apex (Renowned Games), Hyper Casual FX Pack Vol.1, Ultimate 10+ Shaders and
the Unity Particle Pack (Unity Asset Store EULA), and TextMesh Pro.


## Publishing to itch.io

`.github/workflows/publish-itch.yml` uploads the game to itch.io with [butler](https://itch.io/docs/butler/) every time a release is published (or by hand from **Actions > Publish to itch.io**). Every file of the release goes to its channel (web build -> `html5`, Windows -> `windows`, Linux -> `linux`, APK -> `android`).

One-time setup in **Settings > Secrets and variables > Actions**:

- Secret `BUTLER_API_KEY`: an API key from https://itch.io/user/settings/api-keys
- Variable `ITCH_GAME`: the itch.io page as `user/game`, e.g. `miguel-rg14/ivers-tales`

The web build uses the full-window template in `Assets/WebGLTemplates/FullWindow`, so it fills the itch.io frame or the browser window at any size.
