using SwarmLab.Formations.Components;
using SwarmLab.Formations.Jobs;
using SwarmLab.Simulation.Components;
using SwarmLab.Simulation.Systems;
using Unity.Burst;
using Unity.Entities;

namespace SwarmLab.Formations.Systems
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateBefore(typeof(RobotMovementSystem))]
    [BurstCompile]
    public partial struct RingFormationSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<RingFormationRequest>();
            state.RequireForUpdate<RingSettings>();
            state.RequireForUpdate<FormationOrigin>();
            state.RequireForUpdate<RobotTag>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var ecbSingleton = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>();
            var ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged);

            Entity requestEntity = SystemAPI.GetSingletonEntity<RingFormationRequest>();

            var formationSettings = SystemAPI.GetSingleton<RingSettings>();
            var formationOrigin = SystemAPI.GetSingleton<FormationOrigin>();

            int robotCount = SystemAPI.QueryBuilder()
                .WithAll<RobotTag>()
                .Build()
                .CalculateEntityCount();

            var job = new RingFormationJob
            {
                Center = formationOrigin.Position,
                InnerRadius = formationSettings.Radius,
                Spacing = formationSettings.Spacing,
                RobotCount = robotCount
            };

            state.Dependency = job.ScheduleParallel(state.Dependency);

            ecb.RemoveComponent<RingFormationRequest>(requestEntity);
        }
    }
}