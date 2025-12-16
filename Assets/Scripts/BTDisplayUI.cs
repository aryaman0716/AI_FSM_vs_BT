using UnityEngine;
using TMPro;

public class BTDisplayUI : MonoBehaviour
{
    [Header("Game References")]
    public GuardBT guardBT;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI currentBehaviourText;
    public TextMeshProUGUI decisionTimeText;
    public TextMeshProUGUI tickCountText;

    void Update()
    {
        if (guardBT == null) return;

        if (currentBehaviourText != null)
        {
            string behaviour = guardBT.GetCurrentBehaviour();
            currentBehaviourText.text = $"Behaviour: {behaviour}";

            switch (behaviour)
            {
                case "Patrolling":
                    currentBehaviourText.color = Color.red;
                    break;
                case "Chasing":
                    currentBehaviourText.color = Color.yellow;
                    break;
                case "Attacking":
                    currentBehaviourText.color = Color.magenta;
                    break;
            }
        }

        if (decisionTimeText != null)
        {
            float decisionTime = guardBT.GetDecisionTime();
            decisionTimeText.text = $"Decision Time: {decisionTime:F3}ms";
        }

        if (tickCountText != null)
        {
            int tickCount = guardBT.GetTickCount();
            tickCountText.text = $"Tick Count: {tickCount}";
        }
    }
}
