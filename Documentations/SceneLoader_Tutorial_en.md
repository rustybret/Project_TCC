# SceneLoader Tutorial

## Reference Video

[![](https://img.youtube.com/vi/Dp1vMD3wCTw/0.jpg)](https://www.youtube.com/watch?v=Dp1vMD3wCTw)

## 1. Creating a New Scene

- Select Assets > Create > Scene from the Unity main menu to create a new scene. Name the scene SubScene.
- Open SubScene and delete the DirectionalLight and MainCamera.
- Create a Cube and name it Cube_1. Set its Transform position to (3,1,3).
- Check IsTrigger on the Cube's BoxCollider component.

## 2. Deploying Scenes with SceneLoader

- Open the original scene (NewScene.unity).
- Select SceneLoader from the Hierarchy menu to create a SceneLoader object.
- Drag and drop the SubScene.unity you created earlier into the SceneAsset field of the SceneLoader component. This automatically registers the scene with Addressables.
- Deploy the registered scene. Click the EditSettings > Open button in the SceneLoader component, or enable the checkbox in the Hierarchy.
- Configure the scene to deploy automatically when opened in the editor. Change EditSettings > SceneOpenBehaviour in the SceneLoader component to LoadAndEdit.

> Tips: Scene deployment in the editor works regardless of whether the GameObject is enabled or disabled.

## 3. Loading and Unloading Scenes at Runtime

Add logic to automatically load the scene when the player enters a trigger area and unload it when they leave.

- Set the Transform position of the object with the SceneLoader component to (3, 1, 3).
- Add a BoxCollider to this object, check IsTrigger, and set the Size to (5,2,5).
- Uncheck the SceneLoader component to disable it, preventing the scene from loading automatically.
- Add a ScriptMachine and create logic in the graph view to enable or disable the SceneLoader when the player enters or leaves the trigger area.
    - Add an OnTriggerEnter node and connect it to the OnEnable node of the SceneLoader. Set the OnEnable value to True.
    - Add an OnTriggerExit node and connect it to the OnEnable node of the SceneLoader. Set the OnEnable value to False.

> Tips: If SceneLoader is installed, the scene is unloaded when the game starts, leaving the parent scene.  
> This behavior can be toggled using the SceneLoaderOverlay in the SceneView.
> RootOnly: Unloads everything except the parent scene. This is the actual runtime behavior.  
> UseStart: Starts with the specified scene.  
> KeepAll: Maintains the current scenes. Useful for checking component or ScriptMachine behavior.

## 4. Scene Arguments

Change scene behavior based on information from the loading source.

- Add the FlagCollectionContainer and SaveDataControl components to the object with the SceneLoader component.
- Increase the Values in the FlagCollectionContainer component, set the checkbox to False, and name the flag "Cube_1".
- Select Cube_1 in the SubScene and create logic to toggle the Cube's visibility based on the flag held by the owner (the SceneLoader that loaded the scene). Create the following graph:
    - Add a ScriptMachine to Cube_1 and click the Edit Graph button to open the visual scripting environment.
    - Get the owner's SceneLoader.  
    Add the SceneLoaderManager.GetOwner node and set the argument to This.
    - Check the owner's flag information and deactivate Cube_1 if it's disabled.  
    Connect the return value of SceneLoaderManager.GetOwner to FlagCollectionContainer.GetFlag("Cube_1") to get the owner's flag information. Connect this process from OnStart.
    - If the retrieved flag is True, change the material of the Cube_1 object. Add an If node and connect it to the return value of FlagCollectionContainer.GetFlag. Connect a MeshRenderer.SetMaterial node to the False output and set it to an appropriate material.
- Reflect changes within the scene back to the owner. Specifically, update the owner's flag when the character interacts with Cube_1.
    - Add an OnTriggerEnter node.
    - Connect the return value of SceneLoaderManager.GetOwner to FlagCollectionContainer.SetFlag("Cube_1", True).
