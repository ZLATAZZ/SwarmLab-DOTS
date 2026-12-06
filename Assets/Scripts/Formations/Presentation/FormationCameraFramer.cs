using SwarmLab.Formations.Components;
using SwarmLab.Simulation.Components;
using Unity.Entities;
using UnityEngine;

namespace SwarmLab.Formations.Presentation
{
    // Frames the selected formation, not every robot. No per-entity camera polling.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class FormationCameraFramer : MonoBehaviour
    {
        [SerializeField] private FormationRequestBridge _requestBridge;
        [SerializeField] private Rect _safeViewport = new Rect(0.04f, 0.08f, 0.64f, 0.84f);
        [Min(0f)]
        [SerializeField] private float _visualPadding = 1f;
        [Min(0.1f)]
        [SerializeField] private float _minimumDistance = 6f;
        [Min(0.01f)]
        [SerializeField] private float _smoothTime = 0.6f;
        [Tooltip("Leave disabled to keep moving robots visible while changing to a smaller formation.")]
        [SerializeField] private bool _allowZoomIn;

        private Camera _camera;
        private Vector3 _targetPosition;
        private Vector3 _velocity;
        private Vector3 _frameCenter;
        private Vector3 _frameHalfExtents;
        private float _lastAspect;
        private bool _hasTarget;

        private void Awake()
        {
            _camera = GetComponent<Camera>();

            if (_requestBridge == null || _camera.orthographic ||
                Quaternion.Angle(transform.rotation, Quaternion.identity) > 0.1f ||
                _safeViewport.width <= 0f || _safeViewport.height <= 0f ||
                _safeViewport.xMin < 0f || _safeViewport.yMin < 0f ||
                _safeViewport.xMax > 1f || _safeViewport.yMax > 1f)
            {
                Debug.LogError(
                    "FormationCameraFramer requires a FormationRequestBridge, a +Z-facing perspective camera, and a valid viewport rectangle.",
                    this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_requestBridge == null)
            {
                return;
            }

            _requestBridge.FormationRequestSubmitted += OnFormationRequested;

            if (_requestBridge.LastSubmittedFormation.HasValue)
            {
                OnFormationRequested(_requestBridge.LastSubmittedFormation.Value);
            }
        }

        private void OnDisable()
        {
            if (_requestBridge != null)
            {
                _requestBridge.FormationRequestSubmitted -= OnFormationRequested;
            }
        }

        private void OnFormationRequested(FormationKind kind)
        {
            World world = World.DefaultGameObjectInjectionWorld;

            if (world == null || !world.IsCreated)
            {
                return;
            }

            EntityManager manager = world.EntityManager;

            if (!TryGetSingleton(manager, out FormationOrigin origin))
            {
                Debug.LogError("FormationCameraFramer: expected one FormationOrigin.", this);
                return;
            }

            using (EntityQuery robots = manager.CreateEntityQuery(ComponentType.ReadOnly<RobotTag>()))
            {
                int count = robots.CalculateEntityCount();

                if (count == 0)
                {
                    return;
                }

                float xyRadius;
                float zRadius = 0f;

                if (kind == FormationKind.Cluster)
                {
                    if (!TryGetSingleton(manager, out IdleClusterSettings settings))
                    {
                        Debug.LogError("FormationCameraFramer: missing IdleClusterSettings.", this);
                        return;
                    }

                    xyRadius = settings.Radius;
                    zRadius = settings.Radius;
                }
                else if (kind == FormationKind.Square)
                {
                    if (!TryGetSingleton(manager, out SquareSettings settings))
                    {
                        Debug.LogError("FormationCameraFramer: missing SquareSettings.", this);
                        return;
                    }

                    int sideLength = Mathf.CeilToInt(Mathf.Sqrt(count));
                    xyRadius = (sideLength - 1) * settings.Spacing * 0.5f;
                }
                else if (kind == FormationKind.Ring)
                {
                    if (!TryGetSingleton(manager, out RingSettings settings))
                    {
                        Debug.LogError("FormationCameraFramer: missing RingSettings.", this);
                        return;
                    }

                    xyRadius = RingLayoutMath.GetOuterRadius(count, settings.Radius, settings.Spacing);
                }
                else
                {
                    Debug.LogError("FormationCameraFramer: unsupported formation.", this);
                    return;
                }

                _frameCenter = new Vector3(origin.Position.x, origin.Position.y, origin.Position.z);
                _frameHalfExtents = new Vector3(
                    xyRadius + _visualPadding,
                    xyRadius + _visualPadding,
                    zRadius + _visualPadding);

                CalculateTargetPosition();
                _hasTarget = true;
            }
        }

        private void LateUpdate()
        {
            if (!_hasTarget)
            {
                return;
            }

            if (Mathf.Abs(_camera.aspect - _lastAspect) > 0.001f)
            {
                CalculateTargetPosition();
            }

            transform.position = Vector3.SmoothDamp(
                transform.position,
                _targetPosition,
                ref _velocity,
                _smoothTime,
                Mathf.Infinity,
                Time.unscaledDeltaTime);
        }

        private void CalculateTargetPosition()
        {
            float tangentVertical = Mathf.Tan(_camera.fieldOfView * Mathf.Deg2Rad * 0.5f);
            float tangentHorizontal = tangentVertical * _camera.aspect;

            float requiredDistance = _frameHalfExtents.z + Mathf.Max(
                _frameHalfExtents.x / (_safeViewport.width * tangentHorizontal),
                _frameHalfExtents.y / (_safeViewport.height * tangentVertical));

            float distance = Mathf.Max(requiredDistance, _minimumDistance);

            if (!_allowZoomIn)
            {
                distance = Mathf.Max(distance, _frameCenter.z - transform.position.z);
            }

            float xOffset = (0.5f - _safeViewport.center.x) * 2f * distance * tangentHorizontal;
            float yOffset = (0.5f - _safeViewport.center.y) * 2f * distance * tangentVertical;

            _targetPosition = new Vector3(
                _frameCenter.x + xOffset,
                _frameCenter.y + yOffset,
                _frameCenter.z - distance);

            _lastAspect = _camera.aspect;
        }

        private static bool TryGetSingleton<T>(EntityManager manager, out T value) where T : unmanaged, IComponentData
        {
            using (EntityQuery query = manager.CreateEntityQuery(ComponentType.ReadOnly<T>()))
            {
                if (query.CalculateEntityCount() != 1)
                {
                    value = default;
                    return false;
                }

                value = query.GetSingleton<T>();
                return true;
            }
        }
    }
}
