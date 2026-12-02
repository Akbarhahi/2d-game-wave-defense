# 2D Wave Defense Game

A **2D Top-Down Tower / Wave Defense** strategy game built with **Unity 6 (6000.0.75f1)** and **C#**. The player defends the **Arc Reactor** against waves of enemies emerging from summoning portals by building and upgrading **Pulse Turrets** using **Mithril** and **Energy** resources.

---

## Key Features

- **Enemy Wave System (`WaveSpawner`)**
  - Manages sequential enemy waves using *Coroutines* with configurable spawn intervals and randomized spawn spread around portal locations.
  - Tracks active wave state, remaining enemies, and win conditions upon clearing all waves.
- **Turret Defense & Upgrade System (`PulseTurret`)**
  - **Tiered Unlock & Upgrade (Max Level 3):** Players unlock turret slots using Mithril and upgrade them up to Level 3 to boost *Damage* and *Max HP* (automatically restoring full HP upon leveling up).
  - **Auto-Targeting & Projectiles (`Projectile`):** Automatically detects the nearest enemy within attack range and fires projectiles.
  - **Self-Contained World Space UI:** Each turret includes an interactive local UI panel (*Level/HP* status, *Unlock*, and *Upgrade* buttons) toggled by clicking directly on the turret.
- **Enemy AI & Wave Scaling (`EnemyController`)**
  - Supports two distinct enemy archetypes: **Orc** (fast, numerous) and **Tulkun** (high-HP tank with heavy attack damage).
  - **Dynamic Target Priority:** Enemies detect and attack the nearest *Pulse Turret* blocking their path before advancing toward the *Arc Reactor*.
  - **Progressive Wave Scaling:** Enemy HP and *Attack Damage* automatically scale up with each subsequent wave.
- **Resource & Base Management (`ResourceManager` & `ArcReactorHealth`)**
  - Handles earning **Mithril** from defeated enemies, spending Mithril on turrets, and tracking **Energy** capacity via C# events (`Action`) for real-time UI updates.
  - The *Arc Reactor* tracks core health and determines the game-over state if destroyed.

---

## How to Play

1. **Start a Wave:** Click the **Start Wave** button on screen to begin the incoming enemy wave.
2. **Build Defenses:** Click on any **Pulse Turret** slot in the arena to open its interaction menu, then click **Unlock** (costs Mithril).
3. **Upgrade Turrets:** Click an unlocked turret and select **Upgrade** to increase its *Damage* and *Max HP* against stronger enemies in later waves.
4. **Win & Loss Conditions:**
   - **Victory:** Survive and defeat all enemies across every wave.
   - **Defeat:** The *Arc Reactor* is destroyed by enemy attacks.

---

## Project Structure

```text
Assets/
├── assets 2d/          # 2D visual assets (arena background, turret sprites, core, enemies)
├── Code/
│   ├── Base/           # ArcReactorHealth.cs, PulseTurret.cs, Projectile.cs
│   ├── Enemy/          # EnemyController.cs, WaveSpawner.cs
│   └── UI/             # ResourceManager.cs, ResourceUI.cs
├── prefab/             # Configured prefabs (PulseTurret, Projectile, SO_Orc, SO_Tulkun)
└── Scenes/
    └── SampleScene.unity# 2d-game-wave-defense
