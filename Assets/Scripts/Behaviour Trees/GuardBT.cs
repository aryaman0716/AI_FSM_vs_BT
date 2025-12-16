using UnityEngine;

public class GuardBT : MonoBehaviour
{
    [Header("Game References")]
    public Transform player;
    public Transform[] waypoints;

    [Header("Settings")]
    public float detectionRange = 5.0f;
    public float attackRange = 1.5f;
    public float patrolSpeed = 2.0f;
    public float chaseSpeed = 4.0f;

    [Header("Colours")]
    public Color patrolColour = Color.red;
    public Color chaseColour = Color.yellow;
    public Color attackColour = Color.magenta;

    private BTNode rootNode;
    private GuardMovement movement;
    private SpriteRenderer spriteRenderer;
    private PlayerHealth playerHealth;
    private int currentWaypoint = 0;
    private string currentBehaviour = "Patrol";
    private float decisionTime = 0.0f;
    private int tickCount = 0;

    void Start()
    {
        movement = GetComponent<GuardMovement>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
        }
        BuildTree();
    }
    void BuildTree()
    {
        SelectorNode root = new SelectorNode(); 

        //branch 1
        SequenceNode attackBranch = new SequenceNode();
        attackBranch.children.Add(new ActionNode(CheckPlayerInAttackRange));
        attackBranch.children.Add(new ActionNode(Attack));
        root.children.Add(attackBranch);

        //branch2
        SequenceNode chaseBranch = new SequenceNode();
        chaseBranch.children.Add(new ActionNode(CheckPlayerVisible));
        chaseBranch.children.Add(new ActionNode(Chase));
        root.children.Add(chaseBranch);

        //branch 3 
        root.children.Add(new ActionNode(Patrol));
        rootNode = root;
    }
    void Update()
    {
        if (Time.timeScale == 0f) return;

        float startTime = Time.realtimeSinceStartup;
        rootNode.Execute();
        tickCount++;
        decisionTime = (Time.realtimeSinceStartup - startTime) * 1000f;
    }

    NodeStatus CheckPlayerInAttackRange()
    {
        if (player == null) return NodeStatus.FAILURE;

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance < attackRange)
        {
            return NodeStatus.SUCCESS;
        }
        return NodeStatus.FAILURE;
    }
    NodeStatus CheckPlayerVisible()
    {
        if (player == null) return NodeStatus.FAILURE;

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance < detectionRange)
        {
            return NodeStatus.SUCCESS;
        }
        return NodeStatus.FAILURE;
    }
    NodeStatus Attack()
    {
        currentBehaviour = "Attacking";
        spriteRenderer.color = attackColour;

        if (player != null)
        {
            movement.MoveTowards(player.position);
        }
        if (playerHealth != null)
        {
            playerHealth.ApplyDamage(10f);
            Debug.Log(gameObject.name + "is attacking!");
        }
        return NodeStatus.SUCCESS;
    }    
    NodeStatus Chase()
    {
        currentBehaviour = "Chasing";
        movement.moveSpeed = chaseSpeed;
        spriteRenderer.color = chaseColour;

        if (player == null) return NodeStatus.FAILURE;

        movement.MoveTowards(player.position);
        return NodeStatus.RUNNING;
    }
    NodeStatus Patrol()
    {
        currentBehaviour = "Patrolling";
        movement.moveSpeed = patrolSpeed;
        spriteRenderer.color = patrolColour;

        if (waypoints.Length == 0) return NodeStatus.FAILURE;

        Vector2 targetPos = waypoints[currentWaypoint].position;
        movement.MoveTowards(targetPos);
        if (movement.ReachedTarget(targetPos))
        {
            currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
        }
        return NodeStatus.RUNNING;
    }
    public string GetCurrentBehaviour()
    {
        return currentBehaviour;
    }
    public float GetDecisionTime()
    {
        return decisionTime;
    }
    public int GetTickCount()
    {
        return tickCount;
    }

    public void ResetGuard()
    {
        tickCount = 0;
        decisionTime = 0.0f;
        currentBehaviour = "Patrol";
        currentWaypoint = 0;
        spriteRenderer.color = patrolColour;
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
