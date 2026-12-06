using Unity.Mathematics;

namespace SwarmLab.Formations
{
    // Shared layout math for the Burst job and camera framing.
    internal static class RingLayoutMath
    {
        public const int CapacityGrowth = 6;

        public static int GetFirstCapacity(float innerRadius, float spacing)
        {
            return math.max(1, (int)math.floor(2f * math.PI * innerRadius / spacing));
        }

        public static int GetRingStart(int ring, int firstCapacity)
        {
            return ring * firstCapacity + CapacityGrowth * ring * (ring - 1) / 2;
        }

        public static int GetRingIndex(int index, int firstCapacity)
        {
            float b = firstCapacity - CapacityGrowth * 0.5f;
            float nextIndex = index + 1f;
            float root = math.sqrt(b * b + 2f * CapacityGrowth * nextIndex);

            int ring = math.max(0, (int)math.ceil(2f * nextIndex / (b + root)) - 1);
            int start = GetRingStart(ring, firstCapacity);

            if (index < start)
            {
                ring--;
            }
            else if (index >= GetRingStart(ring + 1, firstCapacity))
            {
                ring++;
            }

            return ring;
        }

        public static float GetOuterRadius(int robotCount, float innerRadius, float spacing)
        {
            if (robotCount <= 0)
            {
                return innerRadius;
            }

            int firstCapacity = GetFirstCapacity(innerRadius, spacing);
            int lastRing = GetRingIndex(robotCount - 1, firstCapacity);

            return innerRadius + lastRing * spacing;
        }
    }
}
