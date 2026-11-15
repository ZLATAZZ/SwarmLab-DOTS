using Unity.Entities;
using Unity.Mathematics;

namespace SwarmLab.Simulation.Components
{
    public struct RobotSpawnerConfig : IComponentData
    {
        public Entity RobotPrefab;
        public float3 SpawnCenter;
    }
}