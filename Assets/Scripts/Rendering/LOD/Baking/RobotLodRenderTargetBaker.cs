using SwarmLab.Rendering.Lod.Authoring;
using SwarmLab.Rendering.Lod.Components;
using Unity.Entities;

namespace SwarmLab.Rendering.Lod.Baking
{
    public sealed class RobotLodRenderTargetBaker
        : Baker<RobotLodRenderTargetAuthoring>
    {
        public override void Bake(RobotLodRenderTargetAuthoring authoring)
        {
            Entity entity = GetEntity(
                authoring,
                TransformUsageFlags.None);

            AddComponent<RobotLodRenderTarget>(entity);
        }
    }
}