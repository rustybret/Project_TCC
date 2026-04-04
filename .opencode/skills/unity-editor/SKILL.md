---
name: unity-editor
description: "MUST USE for Unity Editor work. Loads the Unity MCP server on demand for scene inspection, GameObject and component changes, UI Toolkit, assets, prefabs, materials, physics, tests, screenshots, profiling, console review, and builds. Use whenever the task touches a Unity project, scene, prefab, or Editor workflow."
---

# Unity Editor Skill

This skill enables tools and resources for interacting with Unity Editor beyond what is available via CLI and reading logs. 

## Core rule

Load this skill first, then use `skill_mcp` with `mcp_name="unity"` for Unity operations. 

Available tools, resources, and batch_execute size are configured at the project level, and may vary. 

## List of Tools and Resources: 

### Tools 

- edit/code: apply_text_edits, script_apply_edits, create/delete/validate_script, find_in_file, get_sha, manage_script/_capabilities;
- execute/control: batch_execute (multi-op, 10–100x faster), execute_custom_tool, execute_menu_item, debug_request_context, refresh_unity, set_active_instance; 
- search/test/info: find_gameobjects, read_console, run_tests, get_test_job, unity_docs, unity_reflect; 
- manage_: animation/asset/build/camera/components/editor/gameobject/graphics/material/packages/physics/prefabs/probuilder/profiler/scene/script/scriptable_object/shader/texture/tools/ui/vfx.

### Resources 
 
- editor: editor_active_tool/prefab_stage/selection/state/windows; 
- objects: gameobject/_api/_component/_components; 
- prefabs: prefab_api/hierarchy/info; project: 
- project_info/layers/tags; rendering: cameras, renderer_features, rendering_stats, volumes; 
- tests: get_tests, get_tests_for_mode; 
- misc: custom_tools, menu_items, tool_groups, unity_instances.

## First contact in a session

On the first Unity interaction in a session, do this before task-specific work:

1. Load this skill with `skill(name="unity-editor")`
2. Verify the bridge is responding with `manage_editor` telemetry
3. If the project exposes `manage_tools`, run `manage_tools` with `action="sync"`
4. Reload this skill with `skill(name="unity-editor")` so the current session sees the refreshed tool, resource, and prompt surface
5. Determine and Set Unity Instances: MCP for Unity supports multiple Unity Editor instances. To target a specific one: check the unity_instances resource; Use set_active_instance with the Name@hash (e.g., MyProject@abc123)
6. Then inspect the project and continue with the actual task


Preferred bootstrap pattern:

```txt
skill(name="unity-editor")
skill_mcp(mcp_name="unity", tool_name="manage_editor", arguments={"action":"telemetry_status"})
skill_mcp(mcp_name="unity", tool_name="manage_tools", arguments={"action":"sync"})
skill(name="unity-editor")
```

If `manage_tools` is not available in the loaded MCP surface, skip the sync step and continue.

## Performance Tip: 

Use batch_execute for multiple operations — it's 10-100x faster than individual calls! batch mode project setting is default=20 and can be set up to 100. 

## Prompting rules for OMO agents

When using `task(...)` for Unity work:

- include `load_skills=["unity-editor"]`
- keep the prompt outcome-based
- require first-session bootstrap and optional tool sync before mutation when entering a Unity project for the first time
- require inspection before mutation
- require validation after mutation

Good pattern:

```txt
task(category="visual-engineering", load_skills=["unity-editor"], prompt="Update the HUD layout in Unity UI Toolkit, verify visually with screenshots, and report any console errors.")
```

For non-visual Unity logic work, pick the category that matches the task domain, but still load `unity-editor`.

## Example task patterns

### Inspect a scene object

```txt
skill_mcp(mcp_name="unity", tool_name="find_gameobjects", arguments={"search_term":"Main Camera","search_method":"by_name"})
```

### Add a component

```txt
skill_mcp(
  mcp_name="unity",
  tool_name="manage_components",
  arguments={
    "action":"add",
    "target":"Player",
    "search_method":"by_name",
    "component_type":"Rigidbody"
  }
)
```

### Read console output

```txt
skill_mcp(mcp_name="unity", tool_name="read_console", arguments={"action":"get","types":["all"],"count":"30"})
```
