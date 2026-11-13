using SwarmLab.Simulation.Components;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace SwarmLab.Simulation.Jobs
{
    [BurstCompile]
    internal partial struct RobotMovementJob : IJobEntity
    {
        private const float ArrivalThreshold = 0.01f;

        public float DeltaTime;

        private void Execute(ref LocalTransform transform, in RobotMovement movement, in RobotTarget target)
        {
            float3 toTarget = target.Position - transform.Position;
            float distanceSquared = math.lengthsq(toTarget);
            float arrivalThresholdSquared = ArrivalThreshold * ArrivalThreshold;

            if (distanceSquared <= arrivalThresholdSquared)
            {
                transform.Position = target.Position;
                return;
            }

            float distance = math.sqrt(distanceSquared);
            float movementDistance = movement.Speed * DeltaTime;

            if (movementDistance >= distance)
            {
                transform.Position = target.Position;
                return;
            }

            float3 direction = toTarget / distance;
            transform.Position += direction * movementDistance;
        }
    }
}