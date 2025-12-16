using UnityEngine;

public class SimplePatrol : MonoBehaviour
{
    [Header("Patrol Points")]
    public Transform[] waypoints;

    private int currentWaypointIndex = 0;
    private GuardMovement guardMovement;   
    void Start()
    {
        guardMovement = GetComponent<GuardMovement>();

        if (waypoints.Length == 0)
        {
            Debug.LogError("No waypoints assigned for patrol.");
        }
    }

    void Update()
    {
        if (waypoints.Length == 0) return;
        Vector2 targetPosition = waypoints[currentWaypointIndex].position;
        guardMovement.MoveTowards(targetPosition);

        if (guardMovement.ReachedTarget(targetPosition))
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;   
            Debug.Log($"Moving to waypoint " + currentWaypointIndex);  
        }
    }

    // Visualize waypoints in the editor
    private void OnDrawGizmosSelected()   
    {
        Gizmos.color = Color.yellow;
        if (waypoints != null)
        {
            foreach (Transform waypoint in waypoints)
            {
                if (waypoint != null)
                {
                    Gizmos.DrawSphere(waypoint.position, 0.3f);
                }
            }
        }
    }
}
