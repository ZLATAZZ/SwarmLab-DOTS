using UnityEngine;

namespace SwarmLab.Formations.Authoring
{
    public sealed class SquareSettingsAuthoring : MonoBehaviour
    {
        [Min(0.01f)]
        [SerializeField] private float _spacing = 1.0f;

        public float Spacing => _spacing;
    }
}
