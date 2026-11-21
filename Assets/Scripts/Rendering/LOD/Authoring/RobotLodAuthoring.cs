using UnityEngine;

namespace SwarmLab.Rendering.Lod.Authoring
{
    public sealed class RobotLodAuthoring : MonoBehaviour
    {
        [SerializeField] private Transform _referencePoint;

        [SerializeField] private float _mediumDistance;
        [SerializeField] private float _farDistance;

        [SerializeField] private MeshFilter _nearLod;
        [SerializeField] private MeshFilter _mediumLod;
        [SerializeField] private MeshFilter _farLod;

        public Transform ReferencePoint => _referencePoint;

        public float MediumDistance => _mediumDistance;
        public float FarDistance => _farDistance;

        public MeshFilter NearLod => _nearLod;
        public MeshFilter MediumLod => _mediumLod;
        public MeshFilter FarLod => _farLod;
    }
}