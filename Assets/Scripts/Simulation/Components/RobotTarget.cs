using Unity.Entities;
using Unity.Mathematics;

namespace SwarmLab.Simulation.Components
{
    public struct RobotTarget : IComponentData
    {
        public float3 Position;
    }
}