using UnityEngine;
using TMPro;

namespace SwarmLab.Simulation.Presentation
{
    public sealed class FrameMetricsPresenter : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _fpsValue;
        [SerializeField] private TextMeshProUGUI _frameValue;

        private int _frameCount;
        private float _elapsedTime;

        private const float RefreshInterval = 0.5f;

        private void Awake()
        {
            if (_fpsValue == null || _frameValue == null)
            {
                Debug.LogError("FrameMetricsPresenter: TextMeshProUGUI references are not assigned.", this);

                enabled = false;
                return;
            }

            _fpsValue.text = "—";
            _frameValue.text = "—";
        }

        private void Update()
        {
            UpdateFrameMetrics();
        }

        private void UpdateFrameMetrics()
        {
            _frameCount++;
            _elapsedTime += Time.unscaledDeltaTime;

            if (_elapsedTime >= RefreshInterval)
            {
                float fps = _frameCount / _elapsedTime;
                float frameMs = (_elapsedTime / _frameCount) * 1000f;

                _fpsValue.text = fps.ToString("F0");
                _frameValue.text = frameMs.ToString("F2");

                _frameCount = 0;
                _elapsedTime = 0;
            }
        }
    }
}