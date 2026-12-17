<div align="center">

![they cAN'T see Us](docs/media/banner.png)

**Lead an unseen ant colony beneath giant footsteps — read the shadows, grow your strength, and change the fate of the world.**

[Português](README.md) | **English**

[![Play on itch.io](https://img.shields.io/badge/itch.io-play%20now-C63028?style=flat-square&logo=itchdotio&logoColor=F4F6FB&labelColor=131D38)](https://bolamanx.itch.io/they-cant-see-us)

![Unity](https://img.shields.io/badge/Unity-6000.7.0f1-1E408C?style=flat-square&logo=unity&logoColor=F4F6FB&labelColor=131D38)
![C#](https://img.shields.io/badge/C%23-language-1E408C?style=flat-square&labelColor=131D38)
![Windows](https://img.shields.io/badge/platform-Windows-1E408C?style=flat-square&labelColor=131D38)
![Genre](https://img.shields.io/badge/genre-2D%20Adventure%20%2F%20Puzzle-C63028?style=flat-square&labelColor=131D38)
![Players](https://img.shields.io/badge/players-Singleplayer-C63028?style=flat-square&labelColor=131D38)

[About the game](#about-the-game) · [Gallery](#gallery) · [Architecture](#architecture) · [Technical decisions](#technical-decisions) · [Credits](#credits)

</div>

## Table of contents

- [About the game](#about-the-game)
- [Gallery](#gallery)
- [Main systems](#main-systems)
- [How to play](#how-to-play)
- [Architecture](#architecture)
- [Technical decisions](#technical-decisions)
- [Exploring the code](#exploring-the-code)
- [Credits](#credits)
- [License](#license)

## About the game

**they cAN'T see Us** is a singleplayer 2D top-down adventure and puzzle game built with **Unity** and **C#**. You guide a lead ant emerging from a wall crack across a giant room where humans walk right over you without noticing — recruiting follower ants, dodging lethal footsteps, and pushing heavy objects all the way to the Oval Office.

The game was created for **Abyssal's Pixel Game Jam #7** (theme *"No one sees you"*) by **BG Studios** — **Bernardo Perona** (programming and level design) and **Guilherme Souza** (art and sound) — and later ported to **Unity `6000.7.0f1`** with a C# standards refactor and repository cleanup for portfolio showcase.

## Gallery

<div align="center">

<img src="docs/media/gameplay.gif" width="100%" alt="they cAN'T see Us live gameplay showing the ant colony moving across the carpet past shoes, sugar, and pushable objects">

<img src="docs/media/gameplay-colony.jpg" width="49%" alt="Ant colony emerging from the wall crack onto the carpet"> <img src="docs/media/gameplay-action.jpg" width="49%" alt="Ant colony dodging a looming giant shoe shadow">
<img src="docs/media/03-recruit-push.jpg" width="49%" alt="Ant colony crossing a section with sugar, eraser, dress shoe, and paper balls"> <img src="docs/media/final-scene.jpg" width="49%" alt="Final scene in the Oval Office with the red button">

</div>

## Main systems

- **Directional movement and mouse aiming:** the lead ant moves forward and backward at distinct speeds while rotating smoothly toward the mouse cursor.
- **Dynamic colony growth:** recruiting ants scattered across the room appends followers in formation, increases physics mass, and scales the lead collider to match the colony size.
- **Shadow-telegraphed hazards:** patrolling shoes and walking pedestrians project growing shadows before stomping down, giving players clear timing cues to dodge.
- **Alternating pedestrian footsteps:** a pedestrian controller synchronizes left and right shoe cycles through shadow formation, lowering, stomping, and raising phases.
- **Strength-gated pushable objects:** heavy blockers stay locked as kinematic bodies until the colony reaches the required ant count to move them.
- **Environment modifiers:**
  - Floor obstacles temporarily slow the colony while crossing them.
  - Sugar pickups grant a short speed boost to clear dangerous stretches.
- **Screen and audio transitions:** timed fades drive the title intro, ant recruitment/loss transitions, and the Oval Office ending sequence.

## How to play

**Play now:** the game jam version is available on [itch.io](https://bolamanx.itch.io/they-cant-see-us).

The project also runs directly in **Unity Editor `6000.7.0f1`** or as a **Windows** Standalone build — see [Exploring the code](#exploring-the-code) for step-by-step instructions.

| Action | Control |
| --- | --- |
| Start the game (after the intro) | `Enter` |
| Move the colony | `W`, `A`, `S`, `D` or arrow keys |
| Aim / rotate the lead ant | Mouse cursor |

Explore the carpet, watch looming shadows before each stomp lands, recruit more ants to build strength, and push heavy objects blocking the route to the Oval Office.

## Architecture

The project uses a three-scene flow (`Start` -> `Game` -> `FinalScene`), with gameplay scripts isolated in a dedicated Assembly Definition and shared constants for tags, scene names, and pre-hashed Animator identifiers.

### Game loop

The player emerges from the wall crack as the lead ant, reads shoe shadows across the carpet to dodge stomps, recruits follower ants to grow colony strength, grabs sugar boosts to slip past obstacles, pushes heavy objects requiring enough ants, and reaches the Oval Office to trigger the ending.

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/media/gameloop-en-dark.svg">
  <img src="docs/media/gameloop-en-light.svg" alt="they cAN'T see Us game loop: leave the crack, dodge footsteps, recruit ants, grab sugar, push objects, and reach the finale" width="100%">
</picture>

</div>

When a stomping shoe hits the colony, the trailing follower ant detaches with a defeat animation and respawns at its pickup location after a brief fade; if the colony drops to zero ants, the active scene restarts automatically.

### How the systems talk to each other

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/media/systems-en-dark.svg">
  <img src="docs/media/systems-en-light.svg" alt="Input, obstacles and shoes feed the colony, which checks pushable strength and triggers fades and scene changes" width="100%">
</picture>

</div>

In-depth technical notes on each system and on the scene flow are in [`docs/sistemas.md`](docs/sistemas.md) and [`docs/arquitetura.md`](docs/arquitetura.md) (Portuguese).

## Technical decisions

- **Input and physics separation:** keyboard axes and mouse coordinates are sampled on the render loop, while rigidbody translation and rotation run inside the fixed physics step.
- **Late-update camera tracking:** the follow camera updates after physics movement to prevent single-frame jitter.
- **Centralized identifiers:** tags, scene names, and Animator hashes live in a single constants class, avoiding per-frame string lookups.
- **On-demand kinematic locking:** heavy objects remain kinematic with full contact callbacks until enough ants engage them, switching to dynamic physics only when pushable.
- **Unity 6.7 upgrade:** the project was migrated from `2022.3.9f1` to `6000.7.0f1`, adopting current 2D physics APIs (`linearVelocity` and `bodyType`) and a dedicated Assembly Definition for isolated compilation.
- **Preserved animation callbacks:** stomp landing and end-of-credits return hooks remain driven directly by Animation Events without extra polling in `Update`.

## Exploring the code

This repository includes the full Unity project (scenes, prefabs, sprites, animations, audio, and C# scripts), ready to open and build locally:

1. Install **Unity `6000.7.0f1`** via Unity Hub (*Installs → Install Editor*; if the version is not listed, use the [Unity download archive](https://unity.com/releases/editor/archive)). Do not upgrade the project to another version.
2. Clone this repository: `git clone https://github.com/beperona123/TheyCantSeeUs.git`.
3. In Unity Hub, choose *Projects → Add → Add project from disk* and select the repository **root folder** (the one containing `Assets/`, `Packages/` and `ProjectSettings/`), then open it with `6000.7.0f1`.
4. Wait for the first import (the `Library/` folder is not versioned, so Unity reimports assets and restores packages; internet required).
5. Open `Assets/Scenes/Start.unity` (first scene in build order: `Start` -> `Game` -> `FinalScene`), set the Game view to **16:9**, click inside it and press **Play**. Press `Enter` on the opening screen.
6. Optional build: install the *Windows Build Support* module, then *File → Build Profiles → Windows → Build*.

The project uses the classic Input Manager; keep *Active Input Handling* unchanged. A longer guide (in Portuguese) with common issues is in [`docs/como-testar.md`](docs/como-testar.md).

Core gameplay scripts live in `Assets/Scripts/` under the `TheyCantSeeUs` namespace with `TheyCantSeeUs.asmdef`.

## Credits

- **BG Studios** — originally created for **Abyssal's Pixel Game Jam #7**
  - **Bernardo Perona** — Programming & Level Design
  - **Guilherme Souza** — Art & Sound
- **Third-party audio** — each file keeps the original license shown below:

| File | Work and author | License |
| --- | --- | --- |
| `Assets/Audio/Music/(maintheme)Ashbrg - Spy.mp3` | *Spy* — **Ashbrg** (album *Music for Cats*), [Free Music Archive](https://freemusicarchive.org/music/Ashbrg/Music_for_Cats_1467/Spy/) | [CC BY-NC-ND 3.0](https://creativecommons.org/licenses/by-nc-nd/3.0/) |
| `Assets/Audio/Music/(ending)GeeNerve - Carry Me Again.mp3` | *Carry Me Again* — **GeeNerve** (album *Suspense Dance Delights*), [Free Music Archive](https://freemusicarchive.org/music/GeeNerve/Suspense_Dance_Delights/07_Carry_Me_Again_64kb/) | [CC BY-NC-SA 3.0 US](https://creativecommons.org/licenses/by-nc-sa/3.0/us/) |
| `Assets/Audio/ButtonClick/413690__splatfreesound__click.mp3` | *Click* — **SplatFreeSound**, [Freesound](https://freesound.org/people/splatfreesound/sounds/413690/) | [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/) |
| `Assets/Audio/Sound Effects/formiga_mastigando.wav` | *Crunch* — **Mattias "MATTIX" Lahoud** (account *LilMati*), [Freesound](https://freesound.org/people/LilMati/sounds/348112/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `Assets/Audio/Sound Effects/empurrando_objeto.wav` | *Soft Stuff* — **Mattias "MATTIX" Lahoud** (account *LilMati*), [Freesound](https://freesound.org/people/LilMati/sounds/516329/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `Assets/Audio/Sound Effects/formiga_andando.wav` | *Bug's steps* — **Hawkeye_Sprout**, [Freesound](https://freesound.org/people/Hawkeye_Sprout/sounds/469042/) | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) |
| `Assets/Audio/Sound Effects/pisado_inseto.wav` | *20110629.crush.02* — **dobroide**, [Freesound](https://freesound.org/people/dobroide/sounds/123503/) | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) |
| `Assets/Audio/Sound Effects/hard_Stomp.wav` | *Hard Stomp Sound* — **phiIRaco**, [Freesound](https://freesound.org/people/phiIRaco/sounds/512483/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `Assets/Audio/Sound Effects/people_Talking.mp3` | *People_Talking_Event_2* — **SMKoski02**, [Freesound](https://freesound.org/people/SMKoski02/sounds/876329/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `Assets/Audio/Sound Effects/pisada_leve.mp3` | *Stomp studio bang* — **MyInnerWill**, [Freesound](https://freesound.org/people/MyInnerWill/sounds/709243/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `Assets/AudioStartScreen/8 bit Chase.wav` | *Chase 8-Bit* — **Volvion**, [Freesound](https://freesound.org/people/Volvion/sounds/315717/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |

## License

This project is licensed under the **Creative Commons Attribution-NonCommercial-ShareAlike 4.0 International (CC BY-NC-SA 4.0)** license — see [LICENSE](LICENSE) for details. The third-party audio listed under [Credits](#credits) is **not** covered by that license: each file keeps the terms of its author's original license.

---

<div align="center">

Built by **BG Studios** for Abyssal's Pixel Game Jam #7 and updated for Unity 6.7.

</div>
