# SwarmLab-DOTS

A Unity DOTS/ECS technical demo that spawns and animates robot swarms, generates formations, and selects between three mesh-detail levels. The project supports demonstration configurations for **1,000, 10,000, and 100,000 robot entities**. The checked-in scene currently starts with **1,000 robots**.

**Focus:** data-oriented simulation, Burst-compiled jobs, ECS architecture, and practical rendering trade-offs. This is an engineering/portfolio demo, not a finished game.

https://github.com/user-attachments/assets/533fc961-e0cb-463d-8b3c-22e2911e8106

## Features

- **ECS spawning:** a baked entity prefab is instantiated through an Entity Command Buffer (ECB); each robot receives a stable `RobotIndex`.
- **Movement:** a Burst-compiled `IJobEntity` steers robots toward their `RobotTarget`, smooths velocity, and stops them at the destination.
- **Formations:** switch between an idle 3D cluster, a 2D square grid, and concentric 2D rings. Formation jobs calculate destinations in parallel; movement is handled independently.
- **Three mesh LODs:** a Burst-compiled job selects near, medium, or far meshes by squared distance to a configured reference position, updating `MaterialMeshInfo.Mesh` rather than swapping GameObjects.
- **Runtime display:** robot count, approximate FPS, frame time, and current formation.
- **EditMode tests:** isolated ECS worlds verify arrival behavior and ring target geometry.

### Mesh complexity

The repository includes its own simplified robot meshes and matching LOD prefabs. These are the models used in the public demo.

| LOD | Vertices | Triangles |
| --- | ---: | ---: |
| Near | 346 | 308 |
| Medium | 170 | 120 |
| Far | 30 | 20 |

The values above describe the **mesh assets**, not a performance benchmark.

## Architecture

```text
Assets/Scripts/
  Simulation/
    Authoring/    MonoBehaviour input configuration
    Baking/       Prefab and simulation component baking
    Components/   Robot data, targets, movement, spawn requests
    Jobs/         RobotMovementJob
    Systems/      RobotSpawnSystem, RobotMovementSystem
    Presentation/ Robot count UI

  Formations/
    Authoring/    Formation settings and origin
    Baking/       ECS conversion
    Components/   Settings and one-shot request tags
    Jobs/         IdleCluster, Square, Ring generation
    Systems/      Formation request processing
    Presentation/ UI-to-ECS request bridge, labels, frame metrics

  Rendering/LOD/
    Authoring/    Mesh and reference-point configuration
    Baking/       LOD ECS setup
    Components/   Settings and runtime state
    Jobs/         RobotLodJob
    Systems/      RobotLodSystem

Assets/Tests/EditMode/
  RobotMovementTests.cs
  RingFormationTests.cs
```

**Data flow:**

1. Authoring components are baked into ECS components and an entity prefab.
2. `RobotSpawnSystem` creates the requested number of robots using an initialization ECB.
3. UI buttons submit a single formation request through `FormationRequestBridge`.
4. The corresponding formation system schedules an `IJobEntity` to update `RobotTarget`. The request is removed through a simulation ECB.
5. `RobotMovementSystem` moves robots toward their targets.
6. `RobotLodSystem` selects a mesh index for renderable robots based on the configured LOD reference position.

Simulation, formation generation, and rendering are kept separate. The UI bridge is managed Unity code; per-robot computation runs in ECS jobs.

## Requirements

- **Unity Editor:** `6000.3.9f1`
- **Entities:** `1.4.8`
- **Entities Graphics:** `1.4.21`
- **Unity Test Framework:** `1.6.0`
- **Render pipeline:** Universal Render Pipeline (URP)

Other dependencies, including Burst and Collections, are resolved by the Unity Package Manager using `Packages/manifest.json` and `Packages/packages-lock.json`.

## Getting started

1. Clone the repository: `git clone https://github.com/ZLATAZZ/SwarmLab-DOTS.git`.
2. Open the **repository root** as a project in Unity Hub with Unity `6000.3.9f1`.
3. Let Unity import the assets and restore the packages.
4. Open `Assets/Scenes/MainScene.unity` and enter Play Mode.
5. Use **Cluster**, **Square**, and **Ring** to switch formations.

The main scene references `Assets/SubScenes/MainSubScene.unity`, which holds the ECS authoring objects and robot spawner.

### Robot counts

The checked-in SubScene starts with **1,000 robots**. To demonstrate **10,000** or **100,000**, open `Assets/SubScenes/MainSubScene.unity` in the Editor, select **RobotSpawner**, and change `RobotSpawnerAuthoring > Initial Number Of Robots` before entering Play Mode. Higher counts may be demanding on some machines.

The robot count is an **authoring setting**, not an in-game button or live respawn control. Change it between runs.

### LOD configuration

The `RobotLodSettings` GameObject in `MainSubScene` exposes the near/medium/far mesh references, a reference transform, and distance thresholds. The **checked-in 1K preset** uses **Medium Distance = 55** and **Far Distance = 65** Unity units. Distance thresholds are measured from the LOD reference point, not from the camera unless the two positions are explicitly matched.

**Camera and LOD limitations:**

- The LOD reference position is copied from `MainCameraReferencePosition` to an ECS component **during SubScene baking**. It is not updated from the camera or reference Transform every runtime frame.
- The Main Camera (`Assets/Scenes/MainScene.unity`) and `MainCameraReferencePosition` (`Assets/SubScenes/MainSubScene.unity`) are **separate objects**. For the recorded demo presets, they are manually set to the same position in Edit Mode before baking and entering Play Mode.
- Moving the camera during Play Mode changes the view **but does not update the LOD reference position**. LOD selection is recalculated relative to the **fixed baked position**. Editing a reference Transform at runtime alone does not synchronize ECS LOD; a refreshed bake or an explicitly implemented runtime synchronization system would be needed.
- The camera has **no automatic framing or zoom** based on entity count or formation bounds. Different formations can occupy very different extents, so framing is configured manually. There is no runtime camera-follow or camera-to-LOD synchronization feature.

This is a fixed-reference custom mesh-LOD demonstration, **not** a dynamic camera-relative LOD solution.

## Demo Configurations

These are the **manually selected configurations used for the demo captures** at three different population sizes. They are provided to reproduce the **scene layout and camera framing**, not as guaranteed FPS benchmarks. **The repository currently opens with the 1K preset**; 10K and 100K are alternative configurations to apply in the Unity Editor.

| Setting | 1K (checked-in default) | 10K | 100K |
| --- | ---: | ---: | ---: |
| Robot Count | 1,000 | 10,000 | 100,000 |
| Formation Origin | (0, 0, 0) | (0, 0, 0) | (0, 0, 0) |
| Cluster Radius | 15 | 30 | 120 |
| Ring Radius | 3 | 8 | 4 |
| Ring Spacing | 1.2 | 0.85 | 0.85 |
| Square Spacing | 1.5 | 0.85 | 0.85 |
| Main Camera Position (X, Y, Z) | (17, 1, -45) | (33, 1, -90.92) | (124, 2, -300) |
| Main Camera Rotation (X, Y, Z) | (0, 0, 0) | (0, 0, 0) | (0, 0, 0) |
| LOD Reference Position (X, Y, Z) | (17, 1, -45) | (33, 1, -90.92) | (124, 2, -300) |
| Medium Distance | 55 | 105 | 280 |
| Far Distance | 65 | 125 | 330 |

**Shared camera settings for the captures:** Perspective projection, **Vertical FOV 60°**, near/far clipping planes **0.3 / 1000**, Universal Render Pipeline **PC_Renderer**, post-processing enabled, anti-aliasing set to **None**, and camera render shadows enabled. These are camera/scene settings, **not a complete performance-test environment**. The exact Game View resolution and test-machine specifications are not documented here.

### Reproducing a preset

1. Open `Assets/SubScenes/MainSubScene.unity` for editing, then choose `RobotSpawner` and set `Initial Number Of Robots` to the desired count.
2. On `FormationRoot`, set the Cluster, Ring, and Square values from the table.
3. On `MainCameraReferencePosition` in the SubScene, set the corresponding **LOD Reference Position**.
4. On `RobotLodSettings`, set **Medium Distance** and **Far Distance**. Keep the existing near, medium, and far mesh prefab references.
5. In `Assets/Scenes/MainScene.unity`, position and rotate the **Main Camera** using the table. Use the camera settings described above.
6. Apply these changes **before entering Play Mode** and let Unity finish the SubScene bake. Then run the scene and switch formations using the UI.

The reference point is intentionally aligned with the camera **at bake time only**. If the camera is moved while the simulation runs, the LOD reference point will not follow it. Robot count is also fixed per spawn run; change the authoring value between runs rather than expecting live respawning.

## Testing

Open **Window > General > Test Runner**, select **EditMode**, and run the tests.

- `RobotMovementTests.RobotMovement_ArrivedRobotStops` checks that an arrived robot snaps to its target and resets velocity.
- `RingFormationTests.RingFormation_GenerateValidTargets` checks finite target coordinates, allowed ring radii, planar placement, and uniform angular spacing on each ring.

These are deliberately focused tests. They do not constitute full coverage of spawning, all formations, LOD, SubScene baking, or a full runtime build.

## Performance notes

The on-screen counter shows an average FPS and frame time over approximately **0.5 seconds** using `Time.unscaledDeltaTime`. It is a useful interactive indicator, **not** a substitute for Unity Profiler CPU/GPU timings.

For comparable measurements, keep the same hardware, resolution, quality settings, build/Editor mode, camera view, and formation; let the scene settle after spawning or a formation change. Measure each population separately (1k / 10k / 100k). FPS is hardware- and workload-dependent; this README does not claim a universal 100k-robot frame rate.

## Assets

- Public demo meshes: `Assets/Generated/SwarmRobot/`
- Robot and LOD prefabs: `Assets/Prefabs/`
- UI illustrations: `Assets/2D/`
- TextMesh Pro resources and font-license text: `Assets/TextMesh Pro/`

The public demo uses the included simplified robot meshes and does **not** require downloading an Asset Store robot model. Third-party Unity packages and bundled font resources retain their respective license terms.

## Scope and limitations

SwarmLab is intended to show how ECS simulation, formation jobs, and a configurable mesh-LOD pass fit together. It is not a general-purpose crowd simulation package, physics-based collision system, or production-ready camera LOD framework.

The repository includes the editable Unity project and scene; it is **not** a prebuilt executable.
