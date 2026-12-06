using SwarmLab.Rendering.Lod.Components;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace SwarmLab.Rendering.Lod.Presentation
{
    // Runs after FormationCameraFramer.LateUpdate, syncing one singleton only when the camera moves.
    [DefaultExecutionOrder(100)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class RobotLodCameraSync : MonoBehaviour
    {
        private World _world;
        private EntityQuery _settingsQuery;
        private Entity _settingsEntity;
        private bool _hasQuery;
        private bool _hasSynced;
        private bool _reportedInvalidSingleton;
        private Vector3 _lastSyncedPosition;

        private void LateUpdate()
        {
            World currentWorld = World.DefaultGameObjectInjectionWorld;

            if (currentWorld == null || !currentWorld.IsCreated)
            {
                ReleaseQuery();
                return;
            }

            if (_world != currentWorld)
            {
                ReleaseQuery();
                _world = currentWorld;
                _settingsQuery = _world.EntityManager.CreateEntityQuery(ComponentType.ReadOnly<RobotLodSettings>());
                _hasQuery = true;
                _settingsEntity = Entity.Null;
            }

            EntityManager manager = _world.EntityManager;

            if (_settingsEntity == Entity.Null ||
                !manager.Exists(_settingsEntity) ||
                !manager.HasComponent<RobotLodSettings>(_settingsEntity))
            {
                int count = _settingsQuery.CalculateEntityCount();

                if (count == 0)
                {
                    _settingsEntity = Entity.Null;
                    _hasSynced = false;
                    return;
                }

                if (count != 1)
                {
                    if (!_reportedInvalidSingleton)
                    {
                        Debug.LogError("RobotLodCameraSync: expected exactly one RobotLodSettings entity.", this);
                        _reportedInvalidSingleton = true;
                    }

                    return;
                }

                _settingsEntity = _settingsQuery.GetSingletonEntity();
                _hasSynced = false;
                _reportedInvalidSingleton = false;
            }

            Vector3 position = transform.position;

            if (_hasSynced && (position - _lastSyncedPosition).sqrMagnitude < 0.000001f)
            {
                return;
            }

            RobotLodSettings settings = manager.GetComponentData<RobotLodSettings>(_settingsEntity);
            settings.ReferencePosition = new float3(position.x, position.y, position.z);
            manager.SetComponentData(_settingsEntity, settings);

            _lastSyncedPosition = position;
            _hasSynced = true;
        }

        private void OnDisable()
        {
            ReleaseQuery();
        }

        private void OnDestroy()
        {
            ReleaseQuery();
        }

        private void ReleaseQuery()
        {
            if (_hasQuery && _world != null && _world.IsCreated)
            {
                _settingsQuery.Dispose();
            }

            _world = null;
            _settingsEntity = Entity.Null;
            _hasQuery = false;
            _hasSynced = false;
            _reportedInvalidSingleton = false;
        }
    }
}
