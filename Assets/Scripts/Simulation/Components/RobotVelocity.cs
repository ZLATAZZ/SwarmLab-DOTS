using Unity.Entities;
using Unity.Mathematics;

namespace SwarmLab.Simulation.Components
{
    public struct RobotVelocity : IComponentData
    {
        public float3 Value;
    }
}