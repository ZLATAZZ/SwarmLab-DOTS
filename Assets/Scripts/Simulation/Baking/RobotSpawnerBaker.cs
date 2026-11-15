using SwarmLab.Simulation.Authoring;
using SwarmLab.Simulation.Components;
using Unity.Entities;

namespace SwarmLab.Simulation.Baking
{
    public sealed class RobotSpawnerBaker : Baker<RobotSpawnerAuthoring>
    {
        public override void Bake(RobotSpawnerAuthoring authoring)
        {
            Entity spawnerEntity = GetEntity(TransformUsageFlags.None);
            Entity robotPrefabEntity = GetEntity(authoring.RobotPrefab, TransformUsageFlags.Dynamic);

            AddComponent(spawnerEntity, new RobotSpawnerConfig
            {
                RobotPrefab = robotPrefabEntity,
                SpawnCenter = authoring.transform.position
            });

            AddComponent(spawnerEntity, new RobotSpawnRequest
            {
                Count = authoring.InitialNumberOfRobots
            });
        }
    }
}