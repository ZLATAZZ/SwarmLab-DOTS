using SwarmLab.Simulation.Authoring;
using SwarmLab.Simulation.Components;
using Unity.Entities;

namespace SwarmLab.Simulation.Baking
{
    public sealed class RobotMovementBaker : Baker<RobotMovementAuthoring>
    {
        public override void Bake(RobotMovementAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent(entity, new RobotMovement
            {
                Speed = authoring.Speed,
                SteeringStrength = authoring.SteeringStrength
            });
        }
    }
}