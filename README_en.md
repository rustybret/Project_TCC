# Project_TCC v.1.0.2
TCC stands for **Tiny Character Controller**. TCC provides a comprehensive solution for creating your own game.

This repository contains all packages and examples for TCC projects.

Project_TCC is the latest Unity-Chan! project. Enjoy yourselves!

## 2024/02/09: Information and disclaimer
We appreciate your interest in Project_TCC.

This project and repository "Project_TCC" is provided as-is, without any maintenance or release plan.

Therefore, we are unable to monitor bug reports, accept feature requests, or review pull requests for this package.

However, we recognize that some users may wish to continue utilizing and enhancing Project_TCC. In that case, we recommend that you fork the repository. This will allow you to make changes and enhancements as you see fit.

## Release Information
* 2024/02/21 : Project_TCC v.1.0.2 : Bug Fixed version / Merged [PR#1](https://github.com/unity3d-jp/Project_TCC/pull/1)
* 2024/02/19 : Project_TCC v.1.0.1 : Bug Fixed version.
* 2024/02/09 : Project_TCC v.1.0.0 : First Release.


## License Notice
* Project_TCC is licensed by Unity Companion License v.1.3
https://unity.com/ja/legal/licenses/unity-companion-license.

* All character assets "Unity-Chan!" are licensed by Unity-Chan License 2.0(UCL 2.0)
https://unity-chan.com/contents/guideline/
https://unity-chan.com/contents/guideline_en/

* Some sound effects data included in this project was created with GameSynth.
The official GameSynth URL is below:
http://tsugi-studio.com/web/jp/products-gamesynth.html

* This project includes the 'Source Han Sans' font. This font is licensed by Adobe and SIL OPEN FONT LICENSE v.1.1
https://github.com/adobe-fonts/source-han-sans?tab=License-1-ov-file#License-1-ov-file


---
# Project TCC Documentation

## Unity Version Used to Develop Project_TCC
* Unity 2023.2.0f1

## Overview

* Tiny Character Controller (TCC) is a system that implements character behavior by combining multiple small components.

* TCC provides a wide range of features, including basic character movement, jumping, camera control, and more, enabling flexible character expression. By configuring the priority of each component, you can build highly adaptable character control behavior.

* TCC supports external input and also allows control through Visual Scripting.

* It also provides a variety of support features for game development, including utilities for UI display, object pooling, scenario importing, saving game data, safely and easily switching scenes, and scene loading that simplifies scene layering and staged loading.

## Core TCC Concepts

TCC has four core component types for controlling characters.

1. **[Brain](./Documentations/Componentlist_en.md#brain)**
   - A component that updates the character's final position.
   - Aggregates the results of Check, Effect, and Control, then writes them to the Transform.
   - Centrally manages movement, vector calculation, and sensor processing.

2. **[Check](./Documentations/Componentlist_en.md#check)**
   - A sensor component that gathers surrounding information.
   - Handles ground detection, overhead collision checks, vision checks, and more.
   - Caches values during updates and provides the results to other components.

3. **[Control](./Documentations/Componentlist_en.md#control)**
   - A component that controls character movement based on player input.
   - Manages character actions such as movement, jumping, and camera control.
   - Adjusts movement direction, movement speed, jump height, and similar behavior.

4. **[Effect](./Documentations/Componentlist_en.md#effect)**
   - A component that applies additional movement or influence to the character.
   - Handles gravity, platform interaction, additional forces (AddForce), and more.
   - Adds variation and realism to character movement.

By combining these components, you can easily build and customize complex character behavior.

Each component communicates through a network like the one below, collecting the information needed for character control and issuing instructions to update position and behavior.

![TccBasic4Components.png](./Documentations/Images/TccBasic4Components.png "TccBasic4Components")

Control components also have priorities that determine how strongly each one affects the character's position (Transform) and orientation (Rotation). This allows you to attach multiple Controls to a single character GameObject and switch between them depending on the situation.


## Major Functional Component Groups Included in Project_TCC

Below is an overview of the major component groups included in Project_TCC, along with representative component names and their functions. All of them are useful for game development.

For a full list of all Runtime components, see the **project documentation ([English](./Documentations/Componentlist_en.md) / [Japanese](./Documentations/Componentlist_ja.md))**.


---
### 1. [Brain](./Documentations/Componentlist_en.md#brain)
**Overview:** 
- A group of components that aggregate information from TCC Controls, Effects, and more to update character position.

**Representative components:**

- **CharacterBrain**: Updates position using CharacterController. Suitable for action games and leverages CharacterController features.
- **RigidbodyBrain**: Updates position using Rigidbody and behaves based on physics simulation. Suitable for games that require physics.
- **NavmeshBrain**: Updates position using NavmeshAgent, making it suitable for RPGs and other games that restrict movement range with Navmesh.
- **TransformBrain**: Updates character position using Transform. It does not perform Physics or Collider checks, so it is mainly suited for strategy games or games with limited interaction.


---
### 2. [Check](./Documentations/Componentlist_en.md#check)
**Overview:** 
- A group of sensor components that collect information around the character.

**Representative components:**
- **Ground Check**: Detects whether the character is on the ground. It can obtain information such as distance to the ground, slope, and the type of ground object.
- **Head Collision Check**: Detects contact with objects above the character. It performs overhead checks that account for character height and fires events on contact.

---
### 3. [Control](./Documentations/Componentlist_en.md#control)
**Overview:** 
- A group of components that control character movement and facing direction.

**Representative components:**
- **Move Control**: Controls the character's ground movement. It can move the character in the specified direction on the screen.
- **Ladder Move Control**: Implements ladder-climbing behavior. It moves the character within the movement range specified by the Ladder component.

---
### 4. [Effect](./Documentations/Componentlist_en.md#effect)
**Overview:** 
- A group of components that apply additional movement or influence to the character.

**Representative components:**
- **Gravity**: Adds falling caused by gravitational acceleration to the character. While airborne, the character accelerates downward; when grounded, the acceleration returns to zero.
- **MoveWithPlatform**: Makes the character follow moving terrain. When the character is standing on terrain with a MovePlatform component, that terrain's acceleration is added to the character.

These component groups allow TCC to easily build and customize complex character movement.

---
### 5. Utility
**Overview:** 
- Provides helper features and components that address common game development needs.

**Representative components:**
- **Swing Hit Detector**: A component that detects movement-based hit checks for swing or attack actions and contact with other Colliders, then notifies the result. It supports checks within a specific range and along the movement path of contact points, and fires events when contact occurs.
- **Sequential Collision Detector**: A component that has multiple hitboxes and performs collision checks against other objects by enabling them in sequence. It can enable hit detection only at specific timings, making it useful for matching attack ranges to animations.
- **GameObjectPool**: A component that pools and manages GameObjects based on a specific Prefab. By retrieving objects from the pool and returning them after use, it reduces the cost of object creation and destruction.

- **Indicator**: Provides a utility for visually tracking specific targets on the screen in a game or application. It displays an icon as a UI element that represents the target position and adjusts the icon's position and state based on whether the target is on-screen or off-screen.

- **IndicatorPin**: A component for synchronizing UI with coordinates in 3D space. It adjusts the UI position to match the specified coordinates.

### Other Notable Features
- **Scene Loader**: A component for loading a specified asset scene. It provides management of scene loading and unloading, tracks loading progress, and sends events when scene loading completes or when unloading occurs.

- **Game Object Folder**: A component for organizing GameObject hierarchies in the Unity Editor. It treats GameObjects in the hierarchy as "folders," making organization and comments easier.

- **Save System**: A component that collects `IDataContainer` components attached to the same GameObject and its child GameObjects, then saves or loads them as a single JSON file.


---
By combining these component groups, you can flexibly implement complex character behavior and various game systems. A major strength of TCC is that it is structured so developers can easily add their own custom behaviors and features on top of these core components.



## If You Want to Install the Systems Included in Project_TCC into Your Own Unity Project

[Project_TCC System Installation Guide](./Documentations/SystemInstallGuide_en.md) ([Japanese](./Documentations/SystemInstallGuide_JP.md)) explains how to install them.



## If You Want to Create Custom Controls

Please refer to [Creating Custom Controls](./Documentations/Create_your_own_ctrl_en.md) ([Japanese](./Documentations/Create_your_own_ctrl_JP.md)).


## Tutorials
- [My First TCC Tutorial](./Documentations/My_First_TCC_en.md) ([Japanese](./Documentations/My_First_TCC_JP.md))
- [SceneLoader Tutorial](./Documentations/SceneLoader_Tutorial_en.md) ([Japanese](./Documentations/SceneLoader_Tutorial_JP.md))


---
# What Is the Step By Step (SBS) Series?

- The SBS series is the collection of TCC sample scenes included in `Assets/TCC/Scenes` within Project_TCC.
- The SBS series basically adds features in sequence starting from 01-01.
- In order, you can learn various ways to drive a character, such as making it walk, run, and jump.
- You can also start by opening a sample scene that interests you, or one that is closest to the kind of game you want to make, and customize it to get a practical result quickly.
- The SBS series does not cover every TCC feature. TCC has a vast number of features, but the SBS series is designed to provide an initial foothold or the shortest path toward the kind of game you want to create.


### 01.Move Basic Movement
- **UC-01-01 Walk**: Make the character walk.
- **UC-01-02 Walk and Run**: Make the character run.
- **UC-01-03 Move and Jump**: Make the character jump.
- **UC-01-04 Move and DoubleJump**: Make the character double-jump.
- **UC-01-05 Move Jump Crouch**: Make the character crouch and walk while crouching.
- **UC-01-06 TwinStickControl**: Implement movement and line-of-sight control with twin sticks.

### 02.Camera Adding Camera Behavior
- **UC-02-01A SimpleLookAt**: Make the camera look at the character using LookAtConstraint.
- **UC-02-01B SimpleLookAt and Trace**: In addition to LookAt, create a camera that follows the character using PositionConstraint.
- **UC-02-02 Cinemachine LookAt**: Implement smooth look-at behavior using Cinemachine.
- **UC-02-03 Cinemachine TPS Control**: Implement a third-person camera.
- **UC-02-04 Cinemachine 2D Control**: Implement a side-view camera.

### 03.Action Adding Game-Like Actions
- **UC-03-01 Dash**: Enable instantaneous movement for the character.
- **UC-03-02 Rolling**: Implement a rolling evade action for the character.
- **UC-03-03 Attack and Guard**: Implement sword attacks and guarding for the character.
- **UC-03-04 Damage and Dodge**: Make the character able to take damage and dodge.
- **UC-03-05 Down and Wakeup**: Make the character enter a downed state and recover from it.
- **UC-03-06 Sliding**: Enable the character to slide.
- **UC-03-07 AerialKick**: Allow the character to dive downward while jumping.
- **UC-03-08 Wall Jump**: Allow the character to cling to walls and jump again.
- **UC-03-09 Elude and Climb**: Allow the character to hang from a wall edge and move left or right.
- **UC-03-10 Ambrella**: Allow the character to slow their falling speed by holding the jump button during a fall.


### 04.Shooter Implementing TPS Features
- **UC-04-01 Rifle Control**: Use IKBrain to allow the character to hold a gun.
- **UC-04-02 Fire**: Use PooledGameObject so bullets can be fired.
- **UC-04-03 Hit**: Make fired bullets hit walls and targets.
- **UC-04-04 WeaponChange and Reload**: Implement switching between multiple weapons and reloading mechanics.

### 05.Mechanics Creating Practical Gimmicks
- **UC-05-01A Platform**: Implement a moving platform (CharacterBrain).
- **UC-05-01B Platform**: Implement a moving platform (RigidbodyBrain).
- **UC-05-02 CheckpointSystem**: Implement checkpoints.
- **UC-05-03 ScoringSystem**: Implement scoring.
- **UC-05-04 FlagSystem**: Implement a simple flag system.
- **UC-05-05 MobSystem**: Implement roaming mobs.
- **UC-05-06 MobSystem with Vision**: Give roaming mobs vision so their behavior can branch.
- **UC-05-07 MobSystem3(ManualControl)**: Create general-purpose mob behavior usable in a 2D platformer.
- **UC-05-08 SequentialCollisionDetector**: Create hit detection using SequentialCollisionDetector.

### 06.UI Implementing UI Features
- **UC-06-01 SimpleText**: Implement a feature that simply displays text.
- **UC-06-02A MessageBox**: Implement NPC conversations.
- **UC-06-02B MessageBoxEX**: Implement larger-volume NPC conversations.
- **UC-06-03 LifeBar**: Create a life bar.
- **UC-06-04 StaminaBar**: Implement a stamina mechanic.
- **UC-06-05 Minimap**: Implement a minimap.
- **UC-06-06 Indicator**: Implement the Indicator feature for tracing off-screen targets.
- **UC-06-07 PopupMessage Indicator**: Implement popup messages using the Indicator feature.
- **UC-06-08 ShowInputKey**: Implement a scene that visualizes keyboard and mouse input.
- **UC-06-09 IndicatorPin**: Implement a scene that displays damage dealt during attacks.
- **UC-06-10 LifeBar(ObjectPooling)**: Implement a memory-style HP gauge.


### 07.Scene Scene Switching and Multi-Scene Management
- **UC-07-01 SceneLoader Introduction**: An introduction for learning the advantages of multi-scene workflows.
- **UC-07-02 SceneLoader Function**: Learn how to prepare multiple scenes and switch between them interactively.

### 08.Cycle Implementing the Game Cycle
- **UC-08-01A Save and Load Basic**: Learn the basics of the SaveDataControl feature provided by TCC.
- **UC-08-01B Save and Load Function**: A sample that lets you try the DataSave feature broadly.
- **UC-08-02 Save and Load Advanced**: Implement an RPG field using multi-scene workflows and the DataSave feature.

### 09. Additional Samples Playable Games
- **UC-09-01 MaterialPropertyBlock**: Independently fade the roofs of houses that share materials.
- **UC-09-02A DungeonCrawl(Cycle)**: A dungeon exploration game sample with scenes split by area.
- **UC-09-02B DungeonCrawl(Advanced)**: A top-down dungeon exploration game sample.
- **UC-09-03 MetroidVania**: A 2D platform action sample.
- **UC-09-04 2D 3D**: A sample where a 2D sprite character is controlled in a 3D world.
- **UC-09-05 Drone**: A drone racing sample.
- **UC-09-07 CubePuzzle**: A puzzle game sample where you move cubes to create a path.

---
2024/02/09 Unity Technologies Japan

**Unity-Chan! Team**
* Tatsuhiko Yamamura
* Kohei Kyono
* Nobuyuki Kobayashi
* Hiroki Omae
