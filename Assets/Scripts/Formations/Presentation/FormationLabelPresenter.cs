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
            _requestBridge.FormationRequestSubmitted += UpdateLabel;

            UpdateLabel(_requestBridge.LastSubmittedFormationName);
        }

        private void OnDisable()
        {
            if (_requestBridge != null)
            {
                _requestBridge.FormationRequestSubmitted -= UpdateLabel;
            }
        }

        private void UpdateLabel(string formationName)
        {
            _formationLabel.text = formationName == null ? "Waiting..." : $"{formationName}";
        }
    }
}