using Unity.Entities;

namespace SwarmLab.Simulation.Components
{
    public struct RobotMovement : IComponentData
    {
        public float Speed;
        public float SteeringStrength;
    }
}