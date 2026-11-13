using Unity.Burst;
using Unity.Entities;
using SwarmLab.Simulation.Components;
using Unity.Transforms;

namespace SwarmLab.Simulation.Systems
{
    [UpdateInGroup(typeof(InitializationSystemGroup))]
    [RequireMatchingQueriesForUpdate]
    public partial struct RobotSpawnSystem : ISystem
    {

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var ecbSingleton = SystemAPI.GetSingleton<EndInitializationEntityCommandBufferSystem.Singleton>();

            var ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged);


            foreach (var (config, request, spawnerEntity) in SystemAPI.Query<RefRO<RobotSpawnerConfig>, RefRO<RobotSpawnRequest>>().WithEntityAccess())
            {
                for (int i = 0; i < request.ValueRO.Count; i++)
                {
                    Entity robot = ecb.Instantiate(config.ValueRO.RobotPrefab);

                    ecb.SetComponent(robot, new RobotIndex { Value = i });

                    LocalTransform spawnTransform = LocalTransform.FromPosition(config.ValueRO.SpawnCenter);

                    ecb.SetComponent(robot, spawnTransform);

                    ecb.SetComponent(robot, new RobotTarget { Position = config.ValueRO.SpawnCenter });
                }

                ecb.RemoveComponent<RobotSpawnRequest>(spawnerEntity);
            }

        }
    }
}
