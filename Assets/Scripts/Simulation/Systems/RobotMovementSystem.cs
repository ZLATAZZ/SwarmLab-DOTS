using SwarmLab.Simulation.Jobs;
using Unity.Burst;
using Unity.Entities;

namespace SwarmLab.Simulation.Systems
{
    [BurstCompile]
    public partial struct RobotMovementSystem : ISystem
    {
        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var job = new RobotMovementJob
            {
                DeltaTime = SystemAPI.Time.DeltaTime
            };

            state.Dependency = job.ScheduleParallel(state.Dependency);
        }
    }
}