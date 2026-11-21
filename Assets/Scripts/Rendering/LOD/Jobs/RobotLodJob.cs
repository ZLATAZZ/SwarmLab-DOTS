using Unity.Entities;
using Unity.Mathematics;
using SwarmLab.Rendering.Lod.Components;
using Unity.Burst;
using Unity.Rendering;
using Unity.Transforms;


namespace SwarmLab.Rendering.Lod.Jobs
{
    [WithAll(typeof(RobotLodRenderTarget))]
    [BurstCompile]
    internal partial struct RobotLodJob : IJobEntity
    {
        public float3 ReferencePosition;
        public int NearMeshIndex;
        public int MediumMeshIndex;
        public int FarMeshIndex;
        public float MediumDistanceSquared;
        public float FarDistanceSquared;

        public void Execute(ref MaterialMeshInfo materialMeshInfo, in LocalToWorld localToWorld)
        {
            float3 position = localToWorld.Position;

            float distanceSquared = math.distancesq(position, ReferencePosition);

            int selectedMeshIndex;

            if (distanceSquared < MediumDistanceSquared)
            {
                selectedMeshIndex = NearMeshIndex;
            }
            else if (distanceSquared < FarDistanceSquared)
            {
                selectedMeshIndex = MediumMeshIndex;
            }
            else
            {
                selectedMeshIndex = FarMeshIndex;
            }

            if (materialMeshInfo.Mesh != selectedMeshIndex)
            {
                materialMeshInfo.Mesh = selectedMeshIndex;
            }
        }
    }
}