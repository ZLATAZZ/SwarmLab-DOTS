using SwarmLab.Formations.Authoring;
using SwarmLab.Formations.Components;
using Unity.Entities;

namespace SwarmLab.Formations.Baking
{
    public sealed class RingSettingsBaker : Baker<RingSettingsAuthoring>
    {
        public override void Bake(RingSettingsAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.None);

            AddComponent(entity, new RingSettings
            {
                Radius = authoring.Radius,
                Spacing = authoring.Spacing
            });
        }
    }
}
