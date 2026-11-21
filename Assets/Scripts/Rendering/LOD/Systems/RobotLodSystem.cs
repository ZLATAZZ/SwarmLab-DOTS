using Unity.Entities;
using SwarmLab.Rendering.Lod.Components;
using SwarmLab.Rendering.Lod.Jobs;
using Unity.Rendering;
using Unity.Transforms;
using Unity.Burst;

namespace SwarmLab.Rendering.Lod.Systems
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(TransformSystemGroup))]
    [BurstCompile]
    public partial struct RobotLodSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<RobotLodSettings>();
            state.RequireForUpdate<RobotLodRuntimeState>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var settings = SystemAPI.GetSingleton<RobotLodSettings>();
            var runtimeState = SystemAPI.GetSingleton<RobotLodRuntimeState>();

            if (!runtimeState.IsInitialized)
            {
                if (!SystemAPI.HasComponent<MaterialMeshInfo>(settings.NearLodEntity) || 
                    !SystemAPI.HasComponent<MaterialMeshInfo>(settings.MediumLodEntity) || 
                    !SystemAPI.HasComponent<MaterialMeshInfo>(settings.FarLodEntity))
                {
                    return;
                }

                runtimeState.NearMeshIndex = SystemAPI.GetComponent<MaterialMeshInfo>(settings.NearLodEntity).Mesh;
                runtimeState.MediumMeshIndex = SystemAPI.GetComponent<MaterialMeshInfo>(settings.MediumLodEntity).Mesh;
                runtimeState.FarMeshIndex = SystemAPI.GetComponent<MaterialMeshInfo>(settings.FarLodEntity).Mesh;

                runtimeState.IsInitialized = true;
                SystemAPI.SetSingleton(runtimeState);
            }

            var job = new RobotLodJob
            {
                ReferencePosition = settings.ReferencePosition,
                NearMeshIndex = runtimeState.NearMeshIndex,
                MediumMeshIndex = runtimeState.MediumMeshIndex,
                FarMeshIndex = runtimeState.FarMeshIndex,
                MediumDistanceSquared = settings.MediumDistanceSquared,
                FarDistanceSquared = settings.FarDistanceSquared,
            };

            state.Dependency = job.ScheduleParallel(state.Dependency);  
        }
    }
}