using SwarmLab.Simulation.Components;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace SwarmLab.Simulation.Jobs
{
    [BurstCompile]
    internal partial struct RobotMovementJob : IJobEntity
    {
        private const float ArrivalThreshold = 0.01f;

        public float DeltaTime;

        private void Execute(
            ref LocalTransform transform,
            ref RobotVelocity velocity,
            in RobotMovement movement,
            in RobotTarget target)
        {
            float3 toTarget = target.Position - transform.Position;
            float distanceSquared = math.lengthsq(toTarget);

            float arrivalThresholdSquared = ArrivalThreshold * ArrivalThreshold;

            if (distanceSquared <= arrivalThresholdSquared)
            {
                transform.Position = target.Position;
                velocity.Value = float3.zero;
                return;
            }

            float distance = math.sqrt(distanceSquared);
            float3 desiredDirection = toTarget / distance;
            float3 desiredVelocity = desiredDirection * movement.Speed;

            float smoothing = 1.0f - math.exp(-movement.SteeringStrength * DeltaTime);

            velocity.Value = math.lerp(
                velocity.Value,
                desiredVelocity,
                smoothing);

            float3 displacement = velocity.Value * DeltaTime;

            float movementTowardsTarget = math.dot(displacement, desiredDirection);

            if (movementTowardsTarget >= distance)
            {
                transform.Position = target.Position;
                velocity.Value = float3.zero;
                return;
            }

            transform.Position += displacement;
        }
    }
}