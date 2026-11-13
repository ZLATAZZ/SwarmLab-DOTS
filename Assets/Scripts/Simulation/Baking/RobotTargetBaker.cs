using Unity.Entities;
using SwarmLab.Simulation.Authoring;
using SwarmLab.Simulation.Components;

namespace SwarmLab.Simulation.Baking
{
    public sealed class RobotTargetBaker : Baker<RobotTargetAuthoring>
    {
        public override void Bake(RobotTargetAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent(entity, new RobotTarget
            {
                Position = authoring.TargetPosition
            });
        }
    }
}