using SwarmLab.Formations.Authoring;
using SwarmLab.Formations.Components;
using Unity.Entities;

namespace SwarmLab.Formations.Baking
{
    public sealed class SquareSettingsBaker : Baker<SquareSettingsAuthoring>
    {
        public override void Bake(SquareSettingsAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.None);

            AddComponent(entity, new SquareSettings
            {
                Spacing = authoring.Spacing
            });
        }
    }
}
