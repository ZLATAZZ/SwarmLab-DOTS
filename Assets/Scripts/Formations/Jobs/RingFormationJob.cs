using SwarmLab.Simulation.Components;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

namespace SwarmLab.Formations.Jobs
{
    [BurstCompile]
    internal partial struct RingFormationJob : IJobEntity
    {
        public float3 Center;
        public float InnerRadius;
        public float Spacing;
        public int RobotCount;

        private void Execute(ref RobotTarget target, in RobotIndex robotIndex)
        {
            int index = robotIndex.Value;
            int firstCapacity = RingLayoutMath.GetFirstCapacity(InnerRadius, Spacing);
            int ring = RingLayoutMath.GetRingIndex(index, firstCapacity);
            int start = RingLayoutMath.GetRingStart(ring, firstCapacity);

            int capacity = firstCapacity + RingLayoutMath.CapacityGrowth * ring;
            int countInRing = math.min(capacity, RobotCount - start);
            int indexInRing = index - start;

            float angle = 2f * math.PI * indexInRing / countInRing;

            if ((ring & 1) != 0)
            {
                angle += math.PI / countInRing;
            }

            float radius = InnerRadius + ring * Spacing;
            float3 offset = new float3(
                math.cos(angle) * radius,
                math.sin(angle) * radius,
                0f);

            target.Position = Center + offset;
        }
    }
}
