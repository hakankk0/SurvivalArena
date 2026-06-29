# Survival Arena

A 2D rogue-like survival game built entirely from scratch using WPF and C#.

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=.net&logoColor=white)
![WPF](https://img.shields.io/badge/WPF-512BD4?style=for-the-badge&logo=windows&logoColor=white)
![MVVM](https://img.shields.io/badge/MVVM-00599C?style=for-the-badge&logo=windows&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-07405E?style=for-the-badge&logo=sqlite&logoColor=white)

## 📖 About the Project

**Survival Arena** is a personal game project. What makes this project special is that **no external game engine (like Unity or Godot) was used**. I wrote a custom physics, collision, and rendering engine directly on top of WPF Canvas.

To ensure the game runs smoothly with hundreds of enemies on the screen without memory leaks or frame drops, I implemented **Object Pooling** for entity management and spatial grid partitioning for collision detection. Furthermore, the project strictly follows the **MVVM architecture** for clean code separation and utilizes **SQLite** for persisting a local leaderboard system.

## ✨ Key Features

* **Custom Game Engine:** Built entirely within WPF using `CompositionTarget.Rendering` for a stable 60 FPS loop.
* **Optimized Performance:** Extensive use of Object Pooling for enemies, projectiles, particles, and XP orbs to eliminate memory leaks and garbage collection stutters.
* **Gameplay:** Vampire Survivors-like mechanics. Auto-aim, dash with i-frames, and XP magnet systems.
* **Progression:** Dynamic level-up system offering 3 random upgrades with varying rarities (Common, Rare, Epic, Legendary).
* **Progressive Difficulty:** Dynamic difficulty scaling over time, with wave bursts and 5 distinct enemy types (including Bosses and ranged Mages).
* **Visuals & Audio:** "Dark Fantasy Neon" theme, custom particle systems, floating damage text, screen shake, and procedurally generated sound effects.
* **Leaderboard:** SQLite-powered persistent leaderboard.

## 🛠️ Tech Stack

* **Language:** C#
* **Framework:** .NET 8, WPF
* **Architecture:** MVVM
* **Database:** SQLite (Leaderboard)

## 👨‍💻 Author

**Hakan Kırık**
* Computer Programmer & Software Developer
* [LinkedIn](https://linkedin.com/in/hakankirik)
* [GitHub](https://github.com/hakankk0)
