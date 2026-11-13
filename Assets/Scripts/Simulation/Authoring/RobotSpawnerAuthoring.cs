using UnityEngine;

namespace SwarmLab.Simulation.Authoring
{
    public sealed class RobotSpawnerAuthoring : MonoBehaviour
    {
        [SerializeField] private GameObject _robotPrefab;

        [Min(1)]
        [SerializeField] private int _initialNumberOfRobots;

        [SerializeField] private Vector3 _spawnCenter;

        public GameObject RobotPrefab => _robotPrefab;
        public int InitialNumberOfRobots => _initialNumberOfRobots;
        public Vector3 SpawnCenter => _spawnCenter;
    }
}