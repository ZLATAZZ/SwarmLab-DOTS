using Unity.Entities;
using Unity.Mathematics;

namespace SwarmLab.Formations.Components
{
    public struct FormationOrigin : IComponentData
    {
        public float3 Position;
    }
}