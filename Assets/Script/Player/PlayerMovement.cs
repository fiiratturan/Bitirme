using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    Player player;
    public PlayerStats stats;
    [SerializeField]private float moveSpeed;
    float moveHorizontal;
    float moveVertical;
    private Animator animator;
    

    private Rigidbody2D rb;
    // Start is called before the first frame update

    private void Awake()
    {
        player = GetComponent<Player>();  
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        rb.drag = 0f;
        rb.angularDrag = 0f;
        rb.gravityScale = 0f;
        moveSpeed = stats.speed.Value;
    }

    // Update is called once per frame
    void Update()
    {
        moveSpeed = stats.speed.Value;
        moveHorizontal = Input.GetAxis("Horizontal");
        moveVertical = Input.GetAxis("Vertical"); 
        if(moveHorizontal ==0 && moveVertical ==0)
        {
            animator.SetBool("Moving",false);
        }else
        {
            animator.SetBool("Moving", true);
        }
    }

    private void FixedUpdate()
    {
        Vector2 movement = new Vector2(moveHorizontal, moveVertical) ;
        if (movement.magnitude > 1)
        {
            movement = movement.normalized;
        }

        rb.velocity = movement * moveSpeed;
        animator.SetFloat("Horizontal", rb.velocity.x);
        animator.SetFloat("Vertical", rb.velocity.y);
    }
}
