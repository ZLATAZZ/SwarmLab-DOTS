using TMPro;
using UnityEngine;

namespace SwarmLab.Formations.Presentation
{
    public sealed class FormationLabelPresenter : MonoBehaviour
    {
        [SerializeField] private FormationRequestBridge _requestBridge;
        [SerializeField] private TMP_Text _formationLabel;

        private void OnEnable()
        {
            if (_requestBridge == null || _formationLabel == null)
            {
                Debug.LogError("FormationLabelPresenter: Required references are not assigned.", this);

                enabled = false;
                return;
            }

            _requestBridge.FormationRequestSubmitted += UpdateLabel;

            if (_requestBridge.LastSubmittedFormation.HasValue)
            {
                UpdateLabel(_requestBridge.LastSubmittedFormation.Value);
            }
            else
            {
                _formationLabel.text = "Waiting...";
            }
        }

        private void OnDisable()
        {
            if (_requestBridge != null)
            {
                _requestBridge.FormationRequestSubmitted -= UpdateLabel;
            }
        }

        private void UpdateLabel(FormationKind kind)
        {
            _formationLabel.text = kind.ToString();
        }
    }
}
