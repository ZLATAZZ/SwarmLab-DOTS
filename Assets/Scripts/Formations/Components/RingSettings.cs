using Unity.Entities;

namespace SwarmLab.Formations.Components
{
    public struct RingSettings : IComponentData
    {
        public float Radius;
        public float Spacing;
    }
}