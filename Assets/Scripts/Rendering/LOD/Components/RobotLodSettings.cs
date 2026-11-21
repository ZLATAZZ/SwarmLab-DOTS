using Unity.Entities;
using Unity.Mathematics;

namespace SwarmLab.Rendering.Lod.Components
{
    public struct RobotLodSettings : IComponentData
    {
        public float3 ReferencePosition;

        public float MediumDistanceSquared;
        public float FarDistanceSquared;

        public Entity NearLodEntity;
        public Entity MediumLodEntity;
        public Entity FarLodEntity;
    }
}