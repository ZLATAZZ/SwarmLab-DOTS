using SwarmLab.Simulation.Components;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

namespace SwarmLab.Formations.Jobs
{
    [BurstCompile]
    internal partial struct IdleClusterFormationJob : IJobEntity
    {
        public float3 Center;
        public float Radius;

        private void Execute(ref RobotTarget target, in RobotIndex robotIndex)
        {
            var random = new Random((uint)robotIndex.Value + 1u);

            float3 randomDirection = random.NextFloat3Direction();

            float randomVolumeFraction = random.NextFloat();
            float normalizedRadius = math.pow(randomVolumeFraction, 1.0f / 3.0f);
            float distanceFromCenter = Radius * normalizedRadius;

            float3 offset = randomDirection * distanceFromCenter;

            target.Position = Center + offset;
        }
    }
}
