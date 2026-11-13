using UnityEngine;

namespace SwarmLab.Simulation.Authoring
{
    public sealed class RobotMovementAuthoring : MonoBehaviour
    {
        [Min(0.0f)]
        [SerializeField] private float speed = 1.0f;

        public float Speed => speed;
    }
}