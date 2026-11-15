using Unity.Entities;
using Unity.Mathematics;
using Unity.Burst;
using SwarmLab.Simulation.Components;

namespace SwarmLab.Formations.Jobs
{
    [BurstCompile]
    internal partial struct RingFormationJob : IJobEntity
    {
        public float3 Center;
        public float Radius;
        public int RobotCount;

        private void Execute(ref RobotTarget target, in RobotIndex robotIndex)
        {
            float normalizedIndex = (float)robotIndex.Value / RobotCount;
            float angle = normalizedIndex * math.PI * 2f;

            float3 offset = new float3(math.cos(angle), math.sin(angle), 0f) * Radius;

            target.Position = Center + offset;
        }
    }
}
