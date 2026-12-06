using SwarmLab.Formations.Components;
using SwarmLab.Simulation.Components;
using System;
using System.Collections;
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

        public event Action<string> FormationRequestSubmitted;
        public string LastSubmittedFormationName { get; private set; }

        private IEnumerator Start()
        {
            while (World.DefaultGameObjectInjectionWorld == null)
            {
                yield return null;
            }

            _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;

            _formationQuery = _entityManager.CreateEntityQuery(ComponentType.ReadOnly<FormationOrigin>());

            _robotQuery = _entityManager.CreateEntityQuery(ComponentType.ReadOnly<RobotTag>());

            while (_formationQuery.CalculateEntityCount() != 1 || _robotQuery.CalculateEntityCount() == 0)
            {
                yield return null;
            }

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

        private void RequestFormation<T>(FormationKind name) where T : unmanaged, IComponentData
        {
            if (_formationQuery.CalculateEntityCount() != 1)
            {
                Debug.LogError("Expected exactly one FormationOrigin entity.");
                return;
            }

            Entity formationEntity = _formationQuery.GetSingletonEntity();

            ClearPendingRequests(formationEntity);

            _entityManager.AddComponent<T>(formationEntity);

            LastSubmittedFormationName = name.ToString();
            FormationRequestSubmitted?.Invoke(name.ToString());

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
    }
}