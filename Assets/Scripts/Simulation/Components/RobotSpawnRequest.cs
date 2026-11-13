using Unity.Entities;

namespace SwarmLab.Simulation.Components
{
    public struct RobotSpawnRequest : IComponentData
    {
        public int Count;
    }
}