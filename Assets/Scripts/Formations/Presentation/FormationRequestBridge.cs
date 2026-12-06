using System;
using System.Collections;
using SwarmLab.Formations.Components;
using SwarmLab.Simulation.Components;
using Unity.Entities;
using UnityEngine;

namespace SwarmLab.Formations.Presentation
{
    public sealed class FormationRequestBridge : MonoBehaviour
    {
        private EntityManager _entityManager;
        private EntityQuery _formationQuery;
        private EntityQuery _robotQuery;

        private World _world;
        private bool _isReady;
        private bool _queriesCreated;

        public event Action<FormationKind> FormationRequestSubmitted;

        public FormationKind? LastSubmittedFormation { get; private set; }

        private IEnumerator Start()
        {
            while (World.DefaultGameObjectInjectionWorld == null || !World.DefaultGameObjectInjectionWorld.IsCreated)
            {
                yield return null;
            }

            _world = World.DefaultGameObjectInjectionWorld;
            _entityManager = _world.EntityManager;

            _formationQuery = _entityManager.CreateEntityQuery(ComponentType.ReadOnly<FormationOrigin>());

            _robotQuery = _entityManager.CreateEntityQuery(ComponentType.ReadOnly<RobotTag>());

            _queriesCreated = true;

            while (_world.IsCreated)
            {
                int formationCount = _formationQuery.CalculateEntityCount();

                if (formationCount > 1)
                {
                    Debug.LogError("Expected exactly one FormationOrigin entity, but found multiple.", this);
                    yield break;
                }

                if (formationCount == 1 && _robotQuery.CalculateEntityCount() > 0)
                {
                    break;
                }

                yield return null;
            }

            if (!_world.IsCreated)
            {
                yield break;
            }

            _isReady = true;

            RequestIdleCluster();
        }

        public void RequestIdleCluster()
        {
            RequestFormation<IdleClusterFormationRequest>(FormationKind.Cluster);
        }

        public void RequestSquare()
        {
            RequestFormation<SquareFormationRequest>(FormationKind.Square);
        }

        public void RequestRing()
        {
            RequestFormation<RingFormationRequest>(FormationKind.Ring);
        }

        private void RequestFormation<T>(FormationKind kind) where T : unmanaged, IComponentData
        {
            if (!_isReady || _world == null || !_world.IsCreated)
            {
                Debug.LogWarning("Formation ECS world is not ready.", this);
                return;
            }

            if (_formationQuery.CalculateEntityCount() != 1)
            {
                Debug.LogError("Expected exactly one FormationOrigin entity.", this);

                return;
            }

            Entity formationEntity = _formationQuery.GetSingletonEntity();

            ClearPendingRequests(formationEntity);

            _entityManager.AddComponent<T>(formationEntity);

            LastSubmittedFormation = kind;
            FormationRequestSubmitted?.Invoke(kind);
        }

        private void ClearPendingRequests(Entity formationEntity)
        {
            RemoveRequestIfPresent<IdleClusterFormationRequest>(formationEntity);
            RemoveRequestIfPresent<SquareFormationRequest>(formationEntity);
            RemoveRequestIfPresent<RingFormationRequest>(formationEntity);
        }

        private void RemoveRequestIfPresent<T>(Entity formationEntity) where T : unmanaged, IComponentData
        {
            if (_entityManager.HasComponent<T>(formationEntity))
            {
                _entityManager.RemoveComponent<T>(formationEntity);
            }
        }

        private void OnDestroy()
        {
            _isReady = false;

            if (!_queriesCreated || _world == null || !_world.IsCreated)
            {
                return;
            }

            _formationQuery.Dispose();
            _robotQuery.Dispose();

            _queriesCreated = false;
        }
    }
}
