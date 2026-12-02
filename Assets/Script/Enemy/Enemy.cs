using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour, IDamageable, IAttackable
{
    EnemyMovement enemyMovement;
    [SerializeField] private float currenthealth = 0;

    [SerializeField] private float fireResist = 1;
    [SerializeField] private float natureResist = 1;
    [SerializeField] private float waterResist = 1;

    public PlayerStats playerStats;
    public EnemyType enemyType;

    SpriteRenderer spriteRenderer;

    public Animator animator;
    Rigidbody2D enemyRB;
    public GameObject dropItem;
    public PlayerLevel playerLevel;

    public GameObject fireEvolveAnimation;
    public GameObject waterEvolveAnimation;
    

    public float FireResist { get => fireResist; set => fireResist = value; }
    public float NatureResist { get => natureResist; set => natureResist = value; }
    public float WaterResist { get => waterResist; set => waterResist = value; }

    void Start()
    {
        playerLevel = FindObjectOfType<PlayerLevel>();
        enemyRB = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        currenthealth = enemyType.health;
    }
    void Awake()
    {
        enemyMovement = GetComponent<EnemyMovement>();
    }

    public void Attack(IDamageable target)
    {       
        if (target != null && enemyRB != null)
        {
            animator.SetTrigger("attack");
            enemyMovement.IsMoving = false;
        }
        
    }

    public void TakeDamage(float damageAmount)
    {
        currenthealth -= damageAmount;

        if (currenthealth <= 0)
        {
            StartCoroutine(PlayDeathAnimationAndDie());
        }
    }
    private IEnumerator PlayDeathAnimationAndDie()
    {
        animator.SetBool("live", true);

        yield return new WaitForSeconds(0.3f);

        animator.SetBool("live", false);
        Die();
    }
    private void Die()
    {
        DropItem.DropCollectableItem(transform,dropItem);
        playerLevel.GainXP(10);
        Destroy(gameObject);
    }
    /*void DropItem()
    {
        int randomValue = Random.Range(0, 100);
        if(randomValue <= 5f)
        {
            Instantiate(dropItem, transform.position, Quaternion.identity);
        } 
    }*/

    private void OnCollisionEnter2D(Collision2D collision)
    {
        IDamageable target = collision.gameObject.GetComponent<IDamageable>();
        GameObject targetObject = collision.gameObject;
        if (targetObject.CompareTag("Player"))
        {
             Attack(target);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        enemyMovement.IsMoving = true;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        animator.SetTrigger("hurt");
        StartCoroutine(FadeOut(0.5f,0.1f));
    }

    public IEnumerator FadeOut(float fade,float time)
    {
        return FadeHelper.FadeOut(spriteRenderer, fade, time);
    }

    
}
