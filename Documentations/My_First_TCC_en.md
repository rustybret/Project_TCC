# My First TCC Tutorial

In this tutorial, you'll learn the core concepts of TCC, including setting up a game scene, player operations, adding behaviors like gravity and jumping, and changing behavior by switching Control priorities.

## Reference Video
[![](https://img.youtube.com/vi/qSAUngXAQkI/0.jpg)](https://www.youtube.com/watch?v=qSAUngXAQkI)


## 1. Creating a New Scene

- Select File > New Scene from the Unity main menu to create a new scene. Name the scene NewScene.
- Right-click in the Hierarchy panel, select Folder, and rename the new empty object to Level. This will serve as a container for managing the world structure.
- Add a Plane object under the Level object to represent the ground. Set the Plane's Transform position to (0,0,0) to center it.
- Move the DirectionalLight under the Level object.

> Objects placed under a Folder hierarchy are repositioned to the root during game builds or when entering Play Mode.

## 2. Creating the Player

- Right-click in the Hierarchy and select Create Empty to create a new GameObject. Rename it to Player and set its Transform position to (0,0,0).
- Create a Capsule object as a child of the Player object to use as the character model. Set the Capsule's Transform position to (0, 1, 0) to place it at an appropriate height from the ground.
- Similarly, add a Sphere object as a child of the Player object to use as the character's head or a visual accent. Set the Sphere's Transform position to (0, 1.4, 0.5).
- Add a PlayerInput component to the Player to handle input. Click the Create Actions button to create a new InputActionAsset and configure the player operations.
- Add a CharacterBrain component. This makes the CharacterController the target for TCC vector management.
- Select the CharacterSettings component to manage character size and settings. Set Radius to 0.6 and Height to 2 to match the character's shape.

## 3. Adding Movement to the Character

We'll add the simplest form of character movement.

- Add the MoveControl script to the Player. This is a custom script that controls player movement.
- Add a ScriptMachine component to the Player and click the Edit Graph button to open the visual scripting environment.
- In the graph view, place and configure nodes to handle movement based on player input. Specifically, use the OnInputSystemEventVector2 node to capture input events and connect them to the MoveControl movement logic.
    - Add an OnInputSystemEventVector2 node. Set the timing to OnHold and the InputAction to Move.
    - Add the Move method from MoveControl and connect it so it executes on the OnInputSystemEventVector2 timing. Also connect the input result.
    - Add another OnInputSystemEventVector2 node. Set the timing to OnRelease and the InputAction to Move.
    - Similarly, add the Move method from MoveControl and connect it to the new node.

> Tips: The character's movement direction changes based on the screen orientation.

## 4. Adding Gravity

We'll add effects like gravity to the character.

- Add Gravity to the Player.
- Add either the GroundCheck or GroundHeightCheck script to the Player for gravity's ground collision detection.
    - GroundCheck: Performs ground detection using Physics.
    - GroundHeightCheck: Performs ground detection based on coordinates and an assumed ground height.

> Tips: If you use GroundHeightCheck instead of GroundCheck, the character won't fall even if they move outside the terrain.
    
## 5. Adding Jump Logic

We'll add a Control other than Move.

- Add the JumpControl script to the Player to enable jumping.
- Use either the HeadContactCheck or ReachHeightCheck script to detect overhead obstacles.
- In the graph view, place and configure nodes to handle jumping based on player input. Specifically, use the OnInputSystemEventButton node to capture input events and connect them to the JumpControl logic.
    - Add an OnInputSystemEventButton node. Set the timing to OnPressed and the InputAction to Fire.
    - Set the Jump method from JumpControl on the added node.

> Tips: TCC is not an all-in-one feature set; you implement behavior by combining components.

## 6. Facing a Specific Object

Add a Target object to the scene and make the player always face it.

- Add a Sphere object and set its Transform position to (0, 0.5, 3). Check IsTrigger on the SphereCollider component and set Radius to 5.
- Add the LookTargetControl component to the Player and set its Target to the Sphere you just created.
- Set the priority of LookTargetControl to 10.

> Tips: Use priorities to override the character's movement or orientation.

## 7. Facing an Object Only When Nearby

Add logic to make the player face the Target object only when they are close to it (when entering the Trigger).

- In the graph view, place and configure nodes to change the LookTargetControl priority based on player proximity. Specifically, change the priority on OnTriggerEnter and OnTriggerExit.
    - Add an OnTriggerEnter node. Add the SetPriority node from LookTargetControl and connect it to the OnTriggerEnter node. Set the priority value to 10.
    - Add an OnTriggerExit node. Add the SetPriority node from LookTargetControl and connect it to the OnTriggerExit node. Set the priority value to 0.

> Tips: Switch priorities to change the behavior the character should take.
