# DinoRun — 2D Endless Runner (Unity 6 & C#)

A 2D pixel-art endless runner prototype built in **Unity 6 (`6000.3.30f1`)** and **C#**, focused on responsive gameplay feel, modular C# architecture, and reusable Unity systems.

---

## Key Features

- **2-Sprite Looping Parallax Background:** Multi-layer pixel-art environment (Sky, tiled Clouds, Mountains, Ground) driven by a zero-drift 2-sprite horizontal wrap system (`LoopingBackground`, `MapController`) with a static 2D ground collider.
- **Automated Day / Night Cycle:** Smoothly transitions sky, clouds, mountains, and ground lighting every **100 points** (`0–99` Day → `100–199` Night → `200–299` Day, repeating continuously) via `DayNightCycle`.
- **Object Pooling Spawner:** Pre-warmed `Queue`-based **Object Pooling** (`ObstaclePool`, `ObstacleSpawner`, `Hazard`) that spawns and recycles multiple hazard prefabs (`Crate`, `CrateDouble`, animated `Frog`, and dual-altitude `Eagle`) without runtime `Instantiate` / `Destroy` churn, scaling speed and cadence progressively.
- **Responsive Player Controller & 2D Animations:** Built with **Unity's New Input System** and **2D Physics** (`PlayerController`) featuring variable jump height, coyote time, jump buffering, mid-air fast-fall, and crouch with dynamic `BoxCollider2D` resizing to duck underneath high-flying Eagles, synchronized with an Animator state machine (`Dino_Run`, `Dino_Jump`, `Dino_Crouch`).
- **Complete Game Loop, Audio & HUD:** Press-Space start screen, trigger-based Game Over, live score & `PlayerPrefs` high-score persistence, instant pool-reset Restart, Quit button, uGUI + TextMesh Pro HUD (`GameHUDController`), and dedicated BGM/SFX playback (`AudioManager`).

---

## Controls

| Action | Keys |
| :--- | :--- |
| **Start Game** | `Space` |
| **Jump** *(tap for short hop, hold for full jump)* | `Space`, `W`, or `Up Arrow` |
| **Crouch** *(on ground)* / **Fast-Fall** *(in mid-air)* | Hold `Down Arrow`, `S`, or `Left Ctrl` |
| **Restart** *(on Game Over)* | `Space`, `R`, or click `RESTART` |
| **Quit** | Click `QUIT` button |

---

## Project Structure

```text
Assets/
├── Animations/
│   ├── Enemies/         # Frog_Idle, Eagle_Fly clips & Animator Controllers
│   └── Player/          # Dino_Run, Dino_Jump, Dino_Crouch & PlayerAnimator
├── Audio/               # BGM (MusicBackGround) and SFX (CrackEgg, Jump, Hurt, Tap)
├── Prefabs/Hazards/     # Crate, CrateDouble, Frog, Eagle prefabs
├── Scenes/
│   └── SampleScene.unity
├── Scripts/
│   ├── Core/            # GameManager.cs, AudioManager.cs
│   ├── Map/             # LoopingBackground.cs, MapController.cs, DayNightCycle.cs
│   ├── Obstacles/       # Hazard.cs, ObstaclePool.cs, ObstacleSpawner.cs
│   ├── Player/          # PlayerController.cs
│   └── UI/              # GameHUDController.cs
├── enemy/               # Pixel-art enemy sprites
├── map/                 # Sky, Clouds, Mountains, Ground sprites
├── obstacle/            # Crate sprite sheet
└── player/              # Dino sprite sheet
```

---

## How to Run

1. Clone this repository:
   ```bash
   git clone https://github.com/vuthelong123/DinoRun.git
   ```
2. Open the project folder in **Unity Hub** using **Unity `6000.3.30f1`** (or compatible Unity 6 version).
3. Open `Assets/Scenes/SampleScene.unity` and press **Play**.
