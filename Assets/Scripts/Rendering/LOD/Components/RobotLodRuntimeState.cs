using Unity.Entities;

namespace SwarmLab.Rendering.Lod.Components
{
    public struct RobotLodRuntimeState : IComponentData
    {
        public int NearMeshIndex;
        public int MediumMeshIndex;
        public int FarMeshIndex;

        public bool IsInitialized;
    }
}