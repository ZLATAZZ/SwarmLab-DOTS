# SwarmLab-DOTS

A Unity DOTS/ECS technical demo that spawns and animates robot swarms, generates formations, and selects between three mesh-detail levels. The included scene is configured for **100,000 robot entities**.

**Focus:** data-oriented simulation, Burst-compiled jobs, ECS architecture, and practical rendering trade-offs. This is an engineering/portfolio demo, not a finished game.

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

The checked-in SubScene starts with **100,000 robots**, which may be demanding on some machines. For a smaller workload, open `MainSubScene` in the Editor, select **RobotSpawner**, and change `RobotSpawnerAuthoring > Initial Number Of Robots` to **1,000** or **10,000** before entering Play Mode.

The robot count is an **authoring setting**, not an in-game button or live respawn control. Change it between runs.

### LOD configuration

The `RobotLodSettings` GameObject in `MainSubScene` exposes the near/medium/far mesh references, a reference transform, and distance thresholds. The checked-in thresholds are **35** and **45** Unity units.

**Known limitation:** the reference transform position is captured during baking. The LOD system does **not** follow the runtime camera automatically. Moving the Game view or Scene view camera alone does not change the LOD reference position. The demo therefore illustrates mesh selection relative to a fixed configured point, not fully dynamic camera-relative LOD.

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
