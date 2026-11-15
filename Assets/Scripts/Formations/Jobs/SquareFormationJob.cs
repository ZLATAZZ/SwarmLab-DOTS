using SwarmLab.Simulation.Components;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

namespace SwarmLab.Formations.Jobs
{
    [BurstCompile]
    internal partial struct SquareFormationJob : IJobEntity
    {
        public float3 Center;
        public float Spacing;
        public int RobotCount;

        private void Execute(ref RobotTarget target, in RobotIndex robotIndex)
        {
            int sideLength = (int)math.ceil(math.sqrt((float)RobotCount));

            int row = robotIndex.Value / sideLength;
            int column = robotIndex.Value % sideLength;

            float halfSize = (sideLength - 1) * 0.5f;

            float x = (column - halfSize) * Spacing;
            float y = (halfSize - row) * Spacing;

            float3 offset = new float3(x, y, 0.0f);

            target.Position = Center + offset;
        }
    }
}