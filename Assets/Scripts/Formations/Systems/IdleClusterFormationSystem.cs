using SwarmLab.Formations.Components;
using SwarmLab.Formations.Jobs;
using SwarmLab.Simulation.Systems;
using Unity.Burst;
using Unity.Entities;

namespace SwarmLab.Formations.Systems
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateBefore(typeof(RobotMovementSystem))]
    [BurstCompile]
    public partial struct IdleClusterFormationSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<IdleClusterFormationRequest>();
            state.RequireForUpdate<IdleClusterSettings>();
            state.RequireForUpdate<FormationOrigin>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var ecbSingleton = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>();
            var ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged);

            Entity requestEntity = SystemAPI.GetSingletonEntity<IdleClusterFormationRequest>();

            var formationSettings = SystemAPI.GetSingleton<IdleClusterSettings>();
            var formationOrigin = SystemAPI.GetSingleton<FormationOrigin>();

            var job = new IdleClusterFormationJob
            {
                Center = formationOrigin.Position,
                Radius = formationSettings.Radius
            };

            state.Dependency = job.ScheduleParallel(state.Dependency);

            ecb.RemoveComponent<IdleClusterFormationRequest>(requestEntity);
        }
    }
}