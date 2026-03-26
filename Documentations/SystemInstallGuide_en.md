# Project_TCC System Installation Guide

This guide explains the steps for installing the systems included in Project_TCC into your own Unity project.

## Installation Steps

1. **Download Project_TCC**  
   Download `Project_TCC` in [Zip format](https://github.com/unity3d-jp/Project_TCC/archive/refs/heads/main.zip).

2. **Extract the Zip Folder**  
   Extract the downloaded Zip folder.

3. **Place Packages in Your Project**  
   Place the following packages from the extracted folder into your project's `Packages` folder (or reference them as packages):
   - `com.utj.charactercontroller` (Character Control)
   - `com.utj.gameobjectfolder` (GameObject that acts as a folder)
   - `com.utj.savedata` (Saves game progress data)
   - `com.utj.scenarioimporter` (Extracts game-ready scripts from text)
   - `com.utj.sceneloader` (Loads and unloads scenes like GameObjects)

4. **Restart the Unity Editor**  
   After the import is complete, restart the Unity editor.  
   **Note:** Errors may occur in items like `UIElements` immediately after importing. For example, `TypeLoadException: Could not load type 'Utj.SceneManagement.SceneLoadType' from assembly 'GOSubSceneEditor'.` However, these errors won't occur after the next startup, so you can ignore them.

## Using with Visual Scripting

These are the configuration steps for using Visual Scripting.

1. **Initialize Visual Scripting**  
   - Go to `Edit > Project Settings > Visual Scripting` from the menu.
   - Open the `Visual Scripting` tab and click the `Initialize Visual Scripting` button.

   ![SysInst_Image01.png](./Images/SysInst_Image01.png "SysInst_Image01")

2. **Enable Components Used by the Packages**  
   - Open the `Node Library` from the `Generate Nodes` menu.

   ![SysInst_Image02.png](./Images/SysInst_Image02.png "SysInst_Image02")


   - Click the "+" button on the far right to add a new slot and register each of the following assemblies:
     - `Utj.SceneLoader`
     - `Utj.GameDataSave`
     - `Utj.ScenarioImporter`
     - `Utj.TinyCharacterController`

    ![SysInst_Image03.png](./Images/SysInst_Image03.png "SysInst_Image03")


## Using SceneLoader

Addressables must be initialized before using SceneLoader.  
**Note:** If Addressables are not initialized, you won't be able to register scenes with SceneLoader.

1. **Enable Addressables**  
   - Go to `Window > Asset Management > Addressable > Group` from the menu.
   - Click the `Create Addressable Settings` button to enable Addressables.

   ![SysInst_Image04.png](./Images/SysInst_Image04.png "SysInst_Image04")

---
