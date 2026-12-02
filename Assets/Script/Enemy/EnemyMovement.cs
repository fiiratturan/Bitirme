using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Transform target; // Player karakterin Transform bileþeni buraya atanacak.
    private Transform enemy;
    public EnemyType enemyType;
    public float currentMoveSpeed;

    private Rigidbody2D rb;
    private bool isMoving = true;
    public SpriteRenderer spriteRenderer;
    
    public bool IsMoving { get => isMoving; set => isMoving = value; }

    // Start is called before the first frame update
    void Start()
    {
        currentMoveSpeed = enemyType.MoveSpeed;
        enemy = GetComponent<Transform>();
        target = FindObjectOfType<Player>().transform;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null && isMoving)
        {
            Vector2 direction = (target.position - transform.position).normalized;
            rb.velocity = direction * currentMoveSpeed;
        }
        else if(!isMoving)
        {
            rb.velocity = Vector2.zero;
        }


        if(enemy.transform.position.x<target.transform.position.x)
        {
            spriteRenderer.flipX = false;
        }
        else
        {
            spriteRenderer.flipX = true;
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!GameManager.Instance.waterEvolve)
        {
            StartCoroutine(SlowDown(0.5f, 0.5f));
        }            
    }
    public IEnumerator SlowDown(float time,float slowSpeed)
    {
        currentMoveSpeed = slowSpeed;
        yield return new WaitForSeconds(time);
        currentMoveSpeed = enemyType.MoveSpeed;
    }
}
