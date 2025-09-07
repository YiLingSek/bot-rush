# Top-Down 2D Shooter - Bot Rush

## Unity Version
- Unity 6000.1.15f1

## Quick Start
1. Open the project in **Unity 6000.1.15f1**.
2. Load the **Main Game** scene.
3. Press **Play** to start the game.
4. Use **WASD** keys to move your character.
5. **Left-click** to shoot at enemies.
6. Press **Space** to dash (cooldown).
7. Collect power-ups dropped by defeated enemies.
8. Survive as long as possible and achieve high scores.

## Controls
- **Movement**: WASD keys  
- **Shooting**: Left mouse button (aim with mouse cursor)  
- **Dash**: Spacebar (5-second cooldown)  
- **Power-up Collection**: Walk over dropped items  

## Game Rules & Systems

### Core Gameplay
- Top-down 2D shooter with wave-based survival mechanics.  
- Player shoots projectiles at incoming enemies across multiple waves.  
- Enemies drop power-ups randomly when defeated (15% base chance).  
- Score system with combo multipliers for consecutive kills.  
- Player health system with damage feedback and floating damage text.  
- Wave progression system with victory condition.  

### Enemy Types
- **Melee Enemies**: Close-range attackers that damage on contact.  
- **Range Enemies**: Use NavMesh AI to position and cast poison area attacks.  

### Poison System
- Range enemies spawn poison areas that deal continuous damage over time.  
- Poison areas persist for a set duration.  
- Damage applied at intervals with visual feedback.  

### Power-Up System
- **Health Power-ups**: Instant healing  
- **Speed Boost**: Temporary movement speed increase  
- **Attack Damage Boost**: Temporary damage multiplier  
- **Dash Ability**: Permanent ability with cooldown  

### Wave System
- Configurable waves using **ScriptableObject (WaveDataSO)**.  
- Each wave defines enemy types, counts, and spawn timing curves.  
- Progressive difficulty with customizable time intervals.  
- Victory condition: all waves completed.  

### Scoring & Progression
- Base score per enemy kill with streak multipliers.  
- High score tracking with persistent data storage.  
- Combo resets when player takes damage.  

### Audio System
- Background music for different states (Intro, InGame, EndGame).  
- SFX for player actions (shoot, dash, collect, damage, heal).  
- Separate BGM and SFX volume controls.  

---

## Architecture Overview

### Key Classes & Data Flow
PlayerController (Singleton)
├── Entity (base class)
├── IPlayerState (State Pattern)
│ ├── IdleState
│ └── RunState
├── PowerUpManager
└── Input System Actions

Enemy Hierarchy
├── Entity (base class)
├── Enemy (abstract)
│ ├── MeleeEnemy
│ └── RangeEnemy (with poison casting)
└── IPooledObject

Projectile System
├── Bullet (IPooledObject, Entity)
└── Poison (IPooledObject, Entity)
├── Continuous damage over time
├── Area-based collision detection
└── Lifetime management

Collectible System
├── Collectible (abstract base)
└── PowerUp (abstract)
├── HealPowerUp
├── SpeedBoostPowerUp
├── AttackDamagePowerUp
└── RapidFirePowerUp
└── PowerUpsSO (ScriptableObject data)

Wave Management
├── WaveController
└── WaveDataSO (ScriptableObject)
└── Enemy spawn coordination

Core Systems
├── PoolManager (Singleton)
├── GameManager (Singleton)
├── AudioManager (Singleton)
└── UI Systems
├── PowerUpIconUI
├── PowerUpManager
└── FloatingDamageTextItem

### Message Flow
- **Input → PlayerController**: Unity Input System callbacks trigger movement, shooting, dashing  
- **Combat (Entity base class)**: Handles damage, health, attack cooldowns  
- **Wave Management (WaveController)**: Spawns enemies from `WaveDataSO`  
- **Enemy Death → GameManager**: Score, streaks, power-up spawning  
- **Collectibles → PowerUpManager**: UI updates and effect application  
- **Object Lifecycle (PoolManager)**: Handles pooling of enemies/projectiles  
- **Audio Feedback (AudioManager)**: Provides contextual sound effects & music  

---

## Configuration & Tunables

### ScriptableObject Data
- **WaveDataSO**: Enemy types, counts, spawn timing curves.  
  - Location: `Assets/ScriptableObjects/Waves/`  
- **PowerUpsSO**: Names, icons, values, duration.  
  - Location: `Assets/ScriptableObjects/PowerUps/`  

### Inspector-Configurable Values
- **PlayerController**: Movement speed, dash values, attack stats.  
- **Enemy Classes**: Health, speed, damage, score, drop chance.  
- **Bullet System**: Lifetime, speed, damage.  
- **Poison System**: Duration, intervals, damage.  
- **PoolManager**: Pool sizes, prefab refs.  
- **AudioManager**: BGM & SFX settings.  
- **GameManager**: Scene configs, delays, cursor.  

### Persistent Data
- High scores via `PlayerPrefs`.  
- Game statistics (games, kills, best streak).  
- Audio preferences (if implemented).  

---

## Known Issues & Trade-offs

### Strengths
- Robust **object pooling**.  
- Flexible **wave system** with ScriptableObjects.  
- Comprehensive **audio integration**.  
- Persistent **high score tracking**.  
- Modular **manager-based architecture**.  

### Areas for Improvement
- **NavMesh Handling**: Edge cases in ranged enemies.  
- **Singleton Overuse**: Could benefit from dependency injection.  
- **String-Based References**: Pool tags & audio names prone to typos.  
- **Poison Optimization**: Continuous coroutines may impact performance.  
- **Floating Text**: Uses `Destroy()` instead of pooling.  
- **Memory Management**: Coroutine handling improvements possible.  

### Missing Features (due to time)
- **Multiplayer (Mirror)** not implemented.  
- **Save System** beyond high scores.  
