using SwarmLab.Formations.Authoring;
using SwarmLab.Formations.Components;
using Unity.Entities;

namespace SwarmLab.Formations.Baking
{
    public sealed class SphereSettingsBaker : Baker<SphereSettingsAuthoring>
    {
        public override void Bake(SphereSettingsAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.None);

            AddComponent(entity, new SphereSettings
            {
                Radius = authoring.Radius
            });
        }
    }
}
