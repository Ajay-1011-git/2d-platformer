# 2D Platformer — Beta Version

A **2D side-scrolling platformer** built with **Unity** (C#), featuring player movement, combat, enemy AI, a health/damage system, and parallax scrolling backgrounds.

> **Note:** This repository contains only the script files from the Unity project. Scene files, sprites, animations, and other Unity assets are not included.

## Scripts Overview

| Script | Description |
|---|---|
| `PlayerController.cs` | Handles player input (move, run, jump, attack) via Unity's Input System |
| `Knight.cs` | Enemy AI — patrols, flips at walls, and attacks when a target is in range |
| `Damageable.cs` | Health & damage system with invincibility frames |
| `DetectionZone.cs` | Trigger-based collider detection for enemy attack zones |
| `TouchingDirections.cs` | Raycasts to detect ground, wall, and ceiling contact |
| `AnimationStrings.cs` | Centralized animation parameter name constants |
| `FadeRemoveBehaviour.cs` | State machine behaviour that fades out and destroys a sprite on death |
| `ParallaxEffect.cs` | Camera-relative parallax scrolling for background layers |

## Getting Started

1. Create a new **Unity 2D** project (Unity 6 or later recommended).
2. Copy the `Assets/Scripts/` folder into your project's `Assets/` directory.
3. Attach scripts to the appropriate GameObjects and configure in the Inspector.

## License

This project is licensed under the [MIT License](LICENSE).
