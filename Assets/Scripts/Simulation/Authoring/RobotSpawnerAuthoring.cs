using UnityEngine;

namespace SwarmLab.Simulation.Authoring
{
    public sealed class RobotSpawnerAuthoring : MonoBehaviour
    {
        [SerializeField] private GameObject _robotPrefab;
        [Min(1)]
        [SerializeField] private int _initialNumberOfRobots;

        public GameObject RobotPrefab => _robotPrefab;
        public int InitialNumberOfRobots => _initialNumberOfRobots;
    }
}