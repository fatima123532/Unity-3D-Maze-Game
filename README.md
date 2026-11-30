# Unity-3D-Maze-Game

A Unity 3D maze and obstacle course project featuring a Third-Person player controller, animated obstacles, a 3-life health/respawn system, and collectible coins.

## Demo Recording
- **Drive Link for Recording:** *(Add your Google Drive link here)*

## Project Info
- **Unity Version:** `6000.6.3f1`
- **Render Pipeline:** Universal Render Pipeline (`URP 17.6.0`)
- **Main Scene:** `Assets/Scenes/MazeScene.unity`
- **Week 1 Scene:** `Assets/Scenes/ObstacleCourse.unity`
- **Packages & Assets:**
  - Unity Starter Assets (Third Person Character Controller)
  - Cinemachine (`6.6.0`)
  - Input System (`1.20.0`)

## Controls
- **Move:** `W` `A` `S` `D` or Arrow Keys
- **Look / Camera:** Mouse
- **Sprint:** `Left Shift`
- **Jump:** `Space`

## How to Open & Play
1. Open this project folder in **Unity 6000.6.3f1** (via Unity Hub).
2. In the **Project** window, open `Assets/Scenes/MazeScene.unity`.
3. Press **Play** at the top of the Unity Editor.
4. Select `PlayerArmature` in the **Hierarchy** to watch `Current Lives` and `Coins` update in the **Inspector**, or open the **Console** window to see hit, coin collection, and respawn logs.

## Scripts (`Assets/Scripts/`)

### 1. `ScalingObstacle.cs`
Smoothly grows and shrinks an obstacle between two scale values.
- `minScale` (`float`): Minimum uniform scale (default `1f`).
- `maxScale` (`float`): Maximum uniform scale (default `5f`).
- `scaleSpeed` (`float`): Speed of scaling per second (default `1.5f`).
- `isAnimationEnabled` (`bool`): Toggle scaling on/off.

### 2. `MovingObstacle.cs`
Moves an obstacle back and forth between two waypoint Transforms.
- `pointA` (`Transform`): Starting waypoint.
- `pointB` (`Transform`): Target waypoint.
- `moveSpeed` (`float`): Movement speed per second (default `3f`).
- `isAnimationEnabled` (`bool`): Toggle movement on/off.

### 3. `RotatingObstacle.cs`
Continuously rotates an obstacle around a chosen axis.
- `rotationAxis` (`Vector3`): Axis to rotate around (default `Vector3.up`).
- `rotationSpeed` (`float`): Degrees per second (default `90f`).
- `isAnimationEnabled` (`bool`): Toggle rotation on/off.

### 4. `PlayerHealth.cs`
Manages player lives, obstacle damage, and respawning at the start pad.
- `maxLives` (`int`): Maximum player lives (default `3`).
- `currentLives` (`int`): Current remaining lives (visible in Inspector).
- `coins` (`int`): Total collected coins (visible in Inspector).
- `startPoint` (`Transform`): Start pad Transform where the player respawns when lives reach `0`.
- `hitCooldown` (`float`): Delay in seconds before taking damage again (default `1.5f`).

### 5. `CoinCollect.cs`
Rotates collectible coins and increments the player's coin count on trigger collision.
- `coinValue` (`int`): Points/coins added per pickup (default `1`).
- `rotateSpeed` (`float`): Spin speed in degrees per second (default `100f`).
- `playerHealth` (`PlayerHealth`): Reference to the player's `PlayerHealth` component.
