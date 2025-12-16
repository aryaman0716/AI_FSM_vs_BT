using UnityEngine;
using TMPro;

public class FSMDisplayUI : MonoBehaviour
{
    [Header("Game References")]
    public GuardFSM guardFSM;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI currentStateText;
    public TextMeshProUGUI decisionTimeText;
    public TextMeshProUGUI stateChangesText;

    void Update()
    {
        if (guardFSM == null) return;
        
        if (currentStateText != null)
        {
            GuardFSM.GuardState state = guardFSM.GetCurrentState();
            currentStateText.text = $"State: {state}";  
             
            switch (state)
            {
                case GuardFSM.GuardState.Patrol:
                    currentStateText.color = Color.red;
                    break;
                case GuardFSM.GuardState.Chase:
                    currentStateText.color = Color.yellow;
                    break;
                case GuardFSM.GuardState.Attack:
                    currentStateText.color = Color.magenta;
                    break;
                case GuardFSM.GuardState.Return:
                    currentStateText.color = Color.green;
                    break;
            }
        }

        if (decisionTimeText != null)
        {
            float decisionTime = guardFSM.GetDecisionTime();
            decisionTimeText.text = $"Decision Time: {decisionTime:F3}ms";
        }

        if (stateChangesText != null)
        {
            int stateChanges = guardFSM.GetStateChangeCount();
            stateChangesText.text = $"State Changes: {stateChanges}";
        }
    }
}
