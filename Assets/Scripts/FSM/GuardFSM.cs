using UnityEngine;

public class GuardFSM : MonoBehaviour
{
    public enum GuardState
    {
        Patrol,
        Chase,
        Attack,
        Return
    }

    [Header("Game References")]
    public Transform player;
    public Transform[] waypoints;

    [Header("Detection Settings")]
    public float detectionRange = 5f;
    public float attackRange = 1.5f;

    [Header("Speed Settings")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;

    [Header("Visual Debugging")]
    public Color patrolColor = Color.red;
    public Color chaseColor = Color.yellow;
    public Color attackColor = Color.magenta;
    public Color returnColor = Color.green;

    //setting the initial states
    private GuardState currentState = GuardState.Patrol;
    private GuardMovement movement;
    private SpriteRenderer spriteRenderer;
    private int currentWaypointIndex = 0;
    private Vector2 lastPlayerPosition;
    private PlayerHealth playerHealth;

    private float decisionTime = 0f;
    private int stateChanges = 0;

    void Start()
    {
        movement = GetComponent<GuardMovement>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (player == null)
        {
            Debug.LogError("Player reference not set in GuardFSM.");
        }
        else
        {
            playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth == null )
            {
                Debug.Log("FSM Guard: PlayerHealth component not found on Player!");
            }
            else
            {
                Debug.Log("FSM Guard: PlayerHealth component found successfully!");
            }
        }
        if (waypoints.Length == 0)
        {
            Debug.LogError("No waypoints assigned for patrol.");
        }
    }

    void Update()    
    {
        if (Time.timeScale == 0f) return;

        float startTime = Time.realtimeSinceStartup;
        switch (currentState)
        {
            case GuardState.Patrol:   
                PatrolBehaviour();
                break;
            case GuardState.Chase:
                ChaseBehaviour();
                break;
            case GuardState.Attack:
                AttackBehaviour();
                break;
            case GuardState.Return:
                ReturnBehaviour();
                break;
        }
        decisionTime = (Time.realtimeSinceStartup - startTime) * 1000f;    //in milliseconds
    }
    void PatrolBehaviour() 
    {
        movement.moveSpeed = patrolSpeed;
        spriteRenderer.color = patrolColor;

        Vector2 targetWaypoint = waypoints[currentWaypointIndex].position;
        movement.MoveTowards(targetWaypoint);

        if (movement.ReachedTarget(targetWaypoint))
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }

        if (CanSeePlayer())
        {
            lastPlayerPosition = player.position;
            ChangeState(GuardState.Chase);
        }
    }
    void ChaseBehaviour()
    {
        movement.moveSpeed = chaseSpeed;
        spriteRenderer.color = chaseColor;
        if (CanSeePlayer())
        {
            lastPlayerPosition = player.position;
        }
        movement.MoveTowards(lastPlayerPosition);

        float distanceToPlayer = movement.GetDistanceToTarget(player.position);
        if (distanceToPlayer <= attackRange)
        {
            ChangeState(GuardState.Attack);
        }
        else if (!CanSeePlayer() && movement.ReachedTarget(lastPlayerPosition))
        {
            ChangeState(GuardState.Return);
        }
    }
    void AttackBehaviour()
    {
        spriteRenderer.color = attackColor;
        movement.MoveTowards(player.position);

        float distanceToPlayer = movement.GetDistanceToTarget(player.position);
        if (distanceToPlayer <= attackRange) 
        {
            if (playerHealth != null)
            {
                playerHealth.ApplyDamage(10f);
                Debug.Log("FSM Guard is attacking the player!");
            }
        }
        if (distanceToPlayer > attackRange)
        {
            ChangeState(GuardState.Chase);
        }
    }
    void ReturnBehaviour()
    {
        spriteRenderer.color = returnColor;
        movement.moveSpeed = patrolSpeed;
     
        Vector2 nearestWaypoint = FindNearestWaypoint();
        movement.MoveTowards(nearestWaypoint);
        if (movement.ReachedTarget(nearestWaypoint))
        {
            ChangeState(GuardState.Patrol);
        }
        if (CanSeePlayer())
        {
            ChangeState(GuardState.Chase);
        }
    }

    bool CanSeePlayer()
    {
        if (player == null) return false;
        float distanceToPlayer = movement.GetDistanceToTarget(player.position);
        return distanceToPlayer < detectionRange;
    }
    Vector2 FindNearestWaypoint()
    {
        if (waypoints.Length == 0) return transform.position;
        Vector2 nearest = waypoints[0].position;
        float minDistance = Vector2.Distance(transform.position, nearest);

        foreach (Transform waypoint in waypoints)
        {
            float distance = Vector2.Distance(transform.position, waypoint.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = waypoint.position;

                for (int i = 0; i < waypoints.Length; i++)
                {
                    if (waypoints[i] == waypoint)
                    {
                        currentWaypointIndex = i;
                        break;
                    }
                }
            }
        }
        return nearest;
    }
    void ChangeState(GuardState newState)
    {
        if (currentState != newState)
        {
            currentState = newState;
            stateChanges++;
            Debug.Log($"Guard state changed to {newState}. Total changes: {stateChanges}");
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (currentState == GuardState.Chase && player != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, player.position);
        }
    }
    public GuardState GetCurrentState()
    {
        return currentState;
    }
    public float GetDecisionTime()
    {
        return decisionTime;
    }
    public int GetStateChangeCount()
    {
        return stateChanges;
    }

    public void ResetGuard()
    {
        currentState = GuardState.Patrol;
        stateChanges = 0;
        decisionTime = 0f;
        currentWaypointIndex = 0;
        spriteRenderer.color = patrolColor;
    }
}
