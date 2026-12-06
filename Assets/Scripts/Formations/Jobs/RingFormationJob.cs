
using SwarmLab.Simulation.Components;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

namespace SwarmLab.Formations.Jobs
{
    [BurstCompile]
    internal partial struct RingFormationJob : IJobEntity
    {
        private const int CapacityGrowth = 6;

        public float3 Center;
        public float InnerRadius;
        public float Spacing;
        public int RobotCount;

        private void Execute(ref RobotTarget target, in RobotIndex robotIndex)
        {
            int index = robotIndex.Value;

            int firstCapacity = math.max(1, (int)math.floor(2f * math.PI * InnerRadius / Spacing));

            float b = firstCapacity - CapacityGrowth * 0.5f;
            float nextIndex = index + 1f;

            float root = math.sqrt(b * b + 2f * CapacityGrowth * nextIndex);

            int ring = math.max(0, (int)math.ceil(2f * nextIndex / (b + root)) - 1);

            int start = GetRingStart(ring, firstCapacity);

            if (index < start)
            {
                ring--;
                start = GetRingStart(ring, firstCapacity);
            }
            else
            {
                int nextStart = GetRingStart(ring + 1, firstCapacity);

                if (index >= nextStart)
                {
                    ring++;
                    start = nextStart;
                }
            }

            int capacity = firstCapacity + CapacityGrowth * ring;
            int remaining = RobotCount - start;
            int countInRing = math.min(capacity, remaining);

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

        private static int GetRingStart(int ring, int firstCapacity)
        {
            return ring * firstCapacity + CapacityGrowth * ring * (ring - 1) / 2;
        }
    }
}
