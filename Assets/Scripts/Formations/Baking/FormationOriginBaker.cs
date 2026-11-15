using SwarmLab.Formations.Authoring;
using SwarmLab.Formations.Components;
using Unity.Entities;

namespace SwarmLab.Formations.Baking
{
    public sealed class FormationOriginBaker : Baker<FormationOriginAuthoring>
    {
        public override void Bake(FormationOriginAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.None);

            AddComponent(entity, new FormationOrigin
            {
                Position = authoring.transform.position
            });
        }
    }
}
