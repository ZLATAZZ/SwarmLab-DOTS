using SwarmLab.Simulation.Authoring;
using SwarmLab.Simulation.Components;
using Unity.Entities;

namespace SwarmLab.Simulation.Baking
{
    public sealed class RobotBaker : Baker<RobotAuthoring>
    {
        public override void Bake(RobotAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent<RobotTag>(entity);

            AddComponent(entity, new RobotIndex
            {
                Value = 0
            });

            AddComponent<RobotTarget>(entity);
            AddComponent<RobotVelocity>(entity);
        }
    }
}