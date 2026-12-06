# Robot Shooter

**[Play Robot Shooter in your browser](https://user-shiam.github.io/Robot-shooter/)**

## My first game — 2017

In 2017, during my bachelor’s studies, I built Robot Shooter using Unity 5. It was the first game I ever developed.

Years later, I’m revisiting that first game and bringing it to the browser with endless levels, boss encounters and refined animations, while preserving its original artwork and characters.

The browser version and its source are on the [webgl branch](https://github.com/user-shiam/Robot-shooter/tree/webgl).

## Original project

A 2D action-platformer game built with Unity where you control a robot fighting through a hostile alien jungle to reach your stranded transporter. Battle deadly enemies, collect health pickups, and overcome obstacles in this intense survival shooter.

## Features

- **Dynamic Player Controls**: WASD/Arrow keys for movement, space/touch for jumping, mouse click/touch for shooting
- **Touch Support**: Full mobile support with touch-based controls for fire and jump actions
- **Enemy AI**: Intelligent enemies that detect the player, charge when nearby, and patrol the environment
- **Health System**: Health pickups scattered throughout levels, damage feedback with visual effects
- **Platforming Mechanics**: Jump mechanics with ground detection, double-layer control system for desktop/mobile
- **Animation System**: Smooth character animations for movement, jumping, and firing states
- **Audio**: Sound effects for player damage, enemy encounters, and game events
- **Level Design**: Multi-room jungle environment with doors and environmental hazards

## Stack

- **Language**: C#
- **Engine**: Unity 2D
- **Runtime**: .NET Framework (Unity)
- **Notable Components**:
  - Rigidbody2D physics for character movement
  - Animator system for sprite animations
  - UI system (Sliders, Text, Images) for HUD and game state display
  - Audio system for sound management

## How It's Organized

```
Robot-shooter/
├── Assets/
│   ├── scripts/              # Core C# gameplay scripts
│   │   ├── playercontoller.cs         # Player movement, jumping, firing
│   │   ├── playerhealth.cs            # Health management, damage, death
│   │   ├── enemyMovement.cs           # Enemy detection and charging AI
│   │   ├── enemyDamage.cs             # Enemy attack and damage dealing
│   │   ├── ememyhealth.cs             # Enemy health and destruction
│   │   ├── projecttilecontroller.cs   # Bullet physics and behavior
│   │   ├── camerafollow.cs            # Camera tracking player
│   │   ├── door.cs                    # Level transitions
│   │   ├── increasehealth.cs          # Health pickup logic
│   │   ├── left_right.cs              # Directional movement utilities
│   │   ├── upDown.cs                  # Vertical movement utilities
│   │   ├── comoleteGame.cs            # Win condition logic
│   │   ├── restart.cs                 # Game restart functionality
│   │   ├── cleaner.cs                 # Object cleanup
│   │   ├── distroy.cs                 # Destruction mechanics
│   │   └── memuClose.cs               # Menu/UI controls
│   ├── Sprites/               # Character and enemy sprite sheets
│   ├── animation/             # Animation clips for characters
│   ├── audio/                 # Sound effects and music
│   ├── material/              # Physics and rendering materials
│   ├── prefabs/               # Reusable game objects (enemies, bullets, pickups)
│   ├── Fonts/                 # UI font assets
│   └── main.unity             # Main gameplay scene
├── ProjectSettings/           # Unity project configuration
└── 2d-game.exe               # Compiled game executable

```

**How It Fits Together**: The player controller handles input and movement, communicating with the animator for visual feedback. When firing, bullets are instantiated as projectiles that check for collisions with enemies. The enemy movement system detects player proximity via trigger colliders, then applies physics forces to charge at the player. Health systems track damage through public methods called by collision events. The camera follows the player while doors manage level transitions, and the game manager handles win/lose states.

## How to Run It

### Play the Compiled Game
```bash
# Navigate to the game directory
cd Robot-shooter
# Run the executable
./2d-game.exe
```

### Open in Unity (Development)
1. Install Unity 2D (recommended version: 2017+)
2. Clone this repository
3. Open the project folder in Unity
4. Open `Robot-shooter/Assets/main.unity` scene
5. Press **Play** button in the editor

### Controls

**Desktop (Editor/Windows)**
- **Move**: WASD or Arrow Keys
- **Jump**: Spacebar
- **Fire**: Left Mouse Click

**Mobile (Android/iOS)**
- **Fire**: Touch left half of screen
- **Jump**: Touch right half of screen
- **Movement**: Handled by HUD directional controls (if implemented)

## Game Mechanics

### Player
- Health-based damage system with visual feedback
- Momentum-based movement with acceleration
- Jump mechanic with ground detection
- Fire rate limiter (0.5 second delay between shots)
- Faces direction of movement and firing

### Enemies
- Patrol environment with random direction changes
- Detect player within trigger radius
- Charge attack after brief charge time (~1-2 seconds)
- Health depletion on bullet contact
- Death particle effects

### Combat
- Bullet instantiation with rotation based on facing direction
- Collision-based damage application
- Health pickups restore player health
- Game over on player health reaching zero
- Win condition when reaching the transporter

## Recent Updates

- Full touch input support for mobile platforms
- Refactored player controller for dual desktop/mobile input systems
- Enemy AI improvements with detection and charging mechanics
- Enhanced animation system integration
- Health slider UI for player feedback
- Death/victory animation triggers


---

**Last Updated**: 6 December 2026  
**Author**: user-shiam  
**License**: See repository for details

