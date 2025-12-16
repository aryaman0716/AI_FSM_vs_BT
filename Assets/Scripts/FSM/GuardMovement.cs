using UnityEngine;

public class GuardMovement : MonoBehaviour
{
    public float moveSpeed = 3f;

    private Animator animator;
    private Vector2 lastPosition;

    void Start()
    {
        animator = GetComponent<Animator>();
        lastPosition = transform.position;
    }

    public void MoveTowards(Vector2 targetPosition)  
    {
        Vector2 currentPos = transform.position;
        Vector2 direction = (targetPosition - currentPos).normalized;

        if (direction.x > 0.01f)  //threshold amount to prevent flickering when changing direction
        {
            transform.localScale = new Vector3(0.2f, 0.2f, 1.0f);  // Face right
        }

        else if (direction.x < -0.01f)
        {
             transform.localScale = new Vector3(-0.2f, 0.2f, 1.0f);  // Face left
        }
        transform.Translate(direction * moveSpeed * Time.deltaTime);

        UpdateAnimation();
    }

    void UpdateAnimation()
    {
        if (animator == null) return;

        Vector2 currentPos = transform.position;
        float distanceMoved = Vector2.Distance(currentPos, lastPosition);

        bool isMoving = distanceMoved > 0.001;   // the walk animation plays if it moves more than the threshold amount
        animator.SetBool("isMoving", isMoving);

        lastPosition = currentPos;
    }

    public bool ReachedTarget(Vector2 targetPosition, float threshold = 0.2f)    
    {
        float distance = Vector2.Distance(transform.position, targetPosition);
        return distance < threshold;
    }

    public float GetDistanceToTarget(Vector2 point)  
    {
        return Vector2.Distance(transform.position, point);  
    }
}
