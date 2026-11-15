using Unity.Entities;

namespace SwarmLab.Formations.Components
{
    public struct FormationRequest : IComponentData
    {
        public FormationPreset Preset;
    }
}