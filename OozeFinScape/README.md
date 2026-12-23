# OozeFinScape (Ooze + Find + Escape)

## About the Game

**Hidden Object** is a 3D puzzle and survival game in which the player must find a hidden object inside a closed environment while avoiding enemies and interacting with the surrounding objects.

The main mechanic allows the player to change the permeability of certain objects, currently limited to specific walls. By making these walls passable, the player can move between rooms through unconventional paths and explore the environment in different ways.

However, the player is not alone. Two non-hostile AI bots patrol the environment, searching for objects whose properties have been changed by the player. Their objective is to restore these objects to their original states, making it more challenging for the player to reach the hidden object.

## Gameplay Mechanics

- **Object Permeability:** The player can change the permeability of certain walls to pass through them and access other rooms.
- **Environmental Interaction:** Players can interact with objects and modify their properties to discover alternative paths.
- **AI Bots:** Two non-hostile bots search for modified objects and restore them to their original states.
- **Enemy AI:** Two hostile enemies enter the environment after an initial 30-second delay.
- **Health System:** Both the player and enemies have visible health indicators. Their health changes can be observed during combat.
- **AI Navigation:** Both hostile enemies and non-hostile bots use Unity's AI Navigation system to navigate the environment.

## AI Systems

### Non-Hostile Bots

- Search for objects modified by the player.
- Detect changes in object properties.
- Restore modified objects to their original states.
- Use AI Navigation to move around the environment.

### Hostile Enemies

Two different enemy types are implemented:

- **Normal Enemy:** A standard enemy with basic combat behavior.
- **Advanced Enemy:** A more sophisticated enemy with enhanced capabilities.

Additional features:

- Enemies begin entering the environment after the initial 30-second countdown.
- Their health is displayed and can be tracked during combat.
- AI Navigation is used for movement and navigation.

## Health and Combat System

The game includes a health system for both the player and hostile enemies.

- The player's health decreases when attacked.
- Enemy health decreases when the player attacks them.
- Health indicators allow players to monitor the condition of both themselves and their enemies.
- The game ends when the player's health reaches zero.

## Win and Lose Conditions

- **Victory:** The player wins by successfully finding and reaching the hidden object.
- **Defeat:** The player loses when their health reaches zero.

## Technologies Used

- **Unity** – Game engine.
- **C#** – Gameplay programming and AI logic.
- **AI Navigation** – Navigation and movement systems for AI agents.

## Future Development Plans

The project is still under development. Planned improvements include:

- **Mana System:** Introduce a mana-based resource system to limit the number of times the player can use special abilities.
- **Object Scaling:** Allow players to increase or decrease the size of certain objects.
- **Object Inventory:** Enable players to pick up objects and store them in an inventory.
- **Expanded Environmental Interaction:** Extend object manipulation mechanics beyond wall permeability.
- **Visual Improvements:** Enhance the environment's visual quality, lighting, textures, and overall atmosphere.
- **Gameplay Balancing:** Fine-tune enemy behavior, AI difficulty, health values, and resource management.

## Project Status

**In Development**

The core gameplay mechanics, AI navigation systems, health system, and basic win/lose conditions have been implemented. Further development is focused on expanding environmental interactions, introducing resource management, and improving the overall game experience.

---

*Developed as a game development project using Unity and C#.*