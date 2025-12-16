using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>(); 
    }
    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal"); 
        float vertical = Input.GetAxisRaw("Vertical");

        Vector2 movement = new Vector2(horizontal, vertical);

        if (movement.magnitude > 1)
        {
            movement.Normalize();
        }

        if (animator != null)
        {
            bool isMoving = movement.magnitude > 0;
            animator.SetBool("isMoving", isMoving);
        }

        if (horizontal > 0)
        {
            transform.localScale = new Vector3(0.2f, 0.2f, 1.0f);  // Face right
        }

        else if (horizontal < 0)
        {
            transform.localScale = new Vector3(-0.2f, 0.2f, 1.0f);  // Face left
        }
        transform.Translate(movement * moveSpeed * Time.deltaTime);
    }
}
