using SwarmLab.Rendering.Lod.Authoring;
using SwarmLab.Rendering.Lod.Components;
using Unity.Entities;
using UnityEngine;

namespace SwarmLab.Rendering.Lod.Baking
{
    public sealed class RobotLodBaker : Baker<RobotLodAuthoring>
    {
        public override void Bake(RobotLodAuthoring authoring)
        {
            if (authoring.ReferencePoint == null || authoring.NearLod == null || authoring.MediumLod == null || authoring.FarLod == null)
            {
                Debug.LogError("Robot LOD configuration contains missing references.", authoring);
                return;
            }

            if (authoring.MediumDistance <= 0f || authoring.FarDistance <= authoring.MediumDistance)
            {
                Debug.LogError("Robot LOD distances must satisfy: 0 < MediumDistance < FarDistance.", authoring);
                return;
            }

            DependsOn(authoring.ReferencePoint);
            DependsOn(authoring.NearLod);
            DependsOn(authoring.MediumLod);
            DependsOn(authoring.FarLod);

            Entity entity = GetEntity(authoring, TransformUsageFlags.None);

            float mediumDistanceSquared = authoring.MediumDistance * authoring.MediumDistance;

            float farDistanceSquared = authoring.FarDistance * authoring.FarDistance;

            AddComponent(entity, new RobotLodSettings
            {
                ReferencePosition = authoring.ReferencePoint.position,

                MediumDistanceSquared = mediumDistanceSquared,
                FarDistanceSquared = farDistanceSquared,

                NearLodEntity = GetEntity(authoring.NearLod.gameObject, TransformUsageFlags.None),

                MediumLodEntity = GetEntity(authoring.MediumLod.gameObject, TransformUsageFlags.None),

                FarLodEntity = GetEntity(authoring.FarLod.gameObject, TransformUsageFlags.None)
            });

            AddComponent<RobotLodRuntimeState>(entity);
        }
    }
}