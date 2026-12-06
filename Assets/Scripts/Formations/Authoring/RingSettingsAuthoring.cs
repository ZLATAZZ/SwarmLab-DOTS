using UnityEngine;

namespace SwarmLab.Formations.Authoring
{
    public sealed class RingSettingsAuthoring : MonoBehaviour
    {
        [Min(0.01f)]
        [SerializeField] private float _radius = 1.0f;

        [Min(0.01f)]
        [SerializeField] private float _spacing = 0.03f;

        public float Radius => _radius;
        public float Spacing => _spacing;
    }
}
