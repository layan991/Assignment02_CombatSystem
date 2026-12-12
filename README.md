# Assignment 02 – Combat System

## Project Description

A 2D combat game developed using Unity and C# as part of the Game Development course. The player fights against a randomly selected enemy in a pixel-art forest environment.

## Game Controls

- **A / Left Arrow:** Move left.
- **D / Right Arrow:** Move right.
- **Left Mouse Button:** Attack.

## Game Mechanics

- The player and the enemy start with 100 health points.
- Each successful player attack deals 50 damage.
- The enemy automatically approaches the player and attacks when within range.
- One of two enemy types is randomly selected at the beginning of each game:
  - Normal Enemy: Deals 30 damage per attack.
  - Strong Enemy: Deals 60 damage per attack and is tinted green.
- The player wins by defeating the enemy and loses when their health reaches zero.
- A centered "You Won" or "You Lose" message displays the game result.

## Implemented Features

- Player movement and combat animations.
- Enemy movement and attack behavior.
- Shared health system.
- Collider-based hit detection.
- Coroutines and animation timing.
- Prefabs and prefab variants.
- Random enemy spawning.
- Win and lose UI.
- Pixel-art forest background.
- Bonus: Enemy blinking and disappearance after death.

## How to Run

1. Clone or download this repository.
2. Open the project using Unity **6000.3.26f1**.
3. Open the scene `Assets/Scenes/Assignment_02.unity`.
4. Press Play.

## Assets

- Hero Knight – Pixel Art
- Bandits – Pixel Art
- Free Pixel Art Forest

## Developed By

- Tasneem Natur
- Layan Odeh
