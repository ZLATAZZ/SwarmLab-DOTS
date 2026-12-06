
using System.Collections;
using SwarmLab.Simulation.Components;
using TMPro;
using Unity.Entities;
using UnityEngine;

namespace SwarmLab.Simulation.Presentation
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public sealed class RobotCountLabel : MonoBehaviour
    {
        private const float RefreshIntervalSeconds = 0.5f;

        private IEnumerator Start()
        {
            TextMeshProUGUI label = GetComponent<TextMeshProUGUI>();

            WaitForSecondsRealtime refreshDelay = new WaitForSecondsRealtime(RefreshIntervalSeconds);

            while (true)
            {
                World world = World.DefaultGameObjectInjectionWorld;

                if (world == null || !world.IsCreated)
                {
                    label.text = "—";
                    yield return null;
                    continue;
                }

                EntityQuery robotQuery = world.EntityManager.CreateEntityQuery(ComponentType.ReadOnly<RobotTag>());

                while (world.IsCreated)
                {
                    int robotCount = robotQuery.CalculateEntityCount();

                    label.text = robotCount.ToString("N0");

                    yield return refreshDelay;
                }
            }
        }
    }
}
