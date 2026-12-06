using SwarmLab.Formations.Components;
using SwarmLab.Simulation.Components;
using Unity.Entities;
using UnityEngine;

namespace SwarmLab.Formations.Presentation
{
    // Frames formation bounds rather than iterating over individual robots.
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

        [Tooltip("Leave disabled to avoid cropping robots while changing to a smaller formation.")]
        [SerializeField] private bool _allowZoomIn;

        private Camera _camera;
        private Vector3 _targetPosition;
        private Vector3 _velocity;
        private Vector3 _frameCenter;
        private Vector3 _frameHalfExtents;
        private float _lastAspect;
        private Quaternion _lastRotation;
        private bool _hasTarget;
        private bool _configurationValid;

        private void Awake()
        {
            _camera = GetComponent<Camera>();

            if (_requestBridge == null)
            {
                Debug.LogError("FormationCameraFramer: FormationRequestBridge is not assigned.", this);
                enabled = false;
                return;
            }

            if (_camera == null || _camera.orthographic)
            {
                Debug.LogError("FormationCameraFramer: A perspective Camera is required.", this);
                enabled = false;
                return;
            }

            if (_safeViewport.width <= 0f || _safeViewport.height <= 0f ||
                _safeViewport.xMin < 0f || _safeViewport.yMin < 0f ||
                _safeViewport.xMax > 1f || _safeViewport.yMax > 1f)
            {
                Debug.LogError("FormationCameraFramer: Safe Viewport must be a non-empty rectangle inside [0, 1].", this);
                enabled = false;
                return;
            }

            _configurationValid = true;
        }

        private void OnEnable()
        {
            if (!_configurationValid)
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

            if (Mathf.Abs(_camera.aspect - _lastAspect) > 0.001f ||
                Quaternion.Angle(transform.rotation, _lastRotation) > 0.01f)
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
            float tanVertical = Mathf.Tan(_camera.fieldOfView * Mathf.Deg2Rad * 0.5f);
            float tanHorizontal = tanVertical * _camera.aspect;

            Vector3 right = transform.right;
            Vector3 up = transform.up;
            Vector3 forward = transform.forward;

            float halfWidth = Mathf.Abs(right.x) * _frameHalfExtents.x +
                              Mathf.Abs(right.y) * _frameHalfExtents.y +
                              Mathf.Abs(right.z) * _frameHalfExtents.z;

            float halfHeight = Mathf.Abs(up.x) * _frameHalfExtents.x +
                               Mathf.Abs(up.y) * _frameHalfExtents.y +
                               Mathf.Abs(up.z) * _frameHalfExtents.z;

            float halfDepth = Mathf.Abs(forward.x) * _frameHalfExtents.x +
                              Mathf.Abs(forward.y) * _frameHalfExtents.y +
                              Mathf.Abs(forward.z) * _frameHalfExtents.z;

            float horizontalOffset = 2f * Mathf.Abs(_safeViewport.center.x - 0.5f) * tanHorizontal * halfDepth;
            float verticalOffset = 2f * Mathf.Abs(_safeViewport.center.y - 0.5f) * tanVertical * halfDepth;

            float requiredDistance = halfDepth + Mathf.Max(
                (halfWidth + horizontalOffset) / (_safeViewport.width * tanHorizontal),
                (halfHeight + verticalOffset) / (_safeViewport.height * tanVertical));

            float distance = Mathf.Max(
                requiredDistance,
                _minimumDistance,
                halfDepth + _camera.nearClipPlane + 0.1f);

            if (!_allowZoomIn)
            {
                float currentDistance = Vector3.Dot(_frameCenter - transform.position, forward);
                distance = Mathf.Max(distance, currentDistance);
            }

            float xOffset = (_safeViewport.center.x - 0.5f) * 2f * distance * tanHorizontal;
            float yOffset = (_safeViewport.center.y - 0.5f) * 2f * distance * tanVertical;

            _targetPosition = _frameCenter
                - forward * distance
                - right * xOffset
                - up * yOffset;

            _lastAspect = _camera.aspect;
            _lastRotation = transform.rotation;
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
