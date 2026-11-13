using UnityEngine;

namespace SwarmLab.Simulation.Authoring
{
    public sealed class RobotTargetAuthoring : MonoBehaviour
    {
        [SerializeField] private Vector3 _targetPosition;

        public Vector3 TargetPosition => _targetPosition;
    }
}