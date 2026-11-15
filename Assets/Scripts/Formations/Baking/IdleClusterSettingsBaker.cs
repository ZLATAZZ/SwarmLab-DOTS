using SwarmLab.Formations.Authoring;
using SwarmLab.Formations.Components;
using Unity.Entities;

namespace SwarmLab.Formations.Baking
{
    public sealed class IdleClusterSettingsBaker : Baker<IdleClusterSettingsAuthoring>
    {
        public override void Bake(IdleClusterSettingsAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.None);

            AddComponent(entity, new IdleClusterSettings
            {
                Radius = authoring.Radius
            });
        }
    }
}
