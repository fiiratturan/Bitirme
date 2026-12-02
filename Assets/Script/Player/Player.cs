
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;



public class Player : MonoBehaviour, IDamageable
{
    public PlayerStats stats;
    [SerializeField]private float currentHealth = 0;
    private bool isAtackable = true;
    private SpriteRenderer spriteRenderer;
    public UnityEngine.UI.Image healthImage;
    public Sprite[] healthSprites;
    public GameObject GameOverScreen;
    public GameObject restoreHealthAnimation;

    public float CurrentHealth { get => currentHealth; set => currentHealth = value; }

    void Start()
    {
        GameOverScreen.SetActive(false);
        currentHealth = stats.health.Value;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void Update()
    {
        UpdateHealthImage();
    }

    public void TakeDamage(float damageAmount)
    {
        if(currentHealth != 0 && isAtackable)
        {
            currentHealth -= damageAmount;
            StartCoroutine(FadeOut(0.5f, 0.3f));
            StartCoroutine(DontAtackable(0.9f));
        }
        UpdateHealthImage();

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    private void UpdateHealthImage()
    {
        healthImage.sprite = healthSprites[(int)currentHealth];
    }
 
    private void Die()
    {
        GameOverScreen.SetActive(true);
        Time.timeScale = 0f;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject otherObject = collision.gameObject;
        if (otherObject.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject otherObject = collision.gameObject;
        if (otherObject.CompareTag("Meat"))
        {
            StartCoroutine(RestoreHealth.restoreHealth(this));
            ResetHealth();
            UpdateHealthImage();
            Destroy(otherObject);
        }
    }
    public IEnumerator FadeOut(float fade, float time)
    {
        return FadeHelper.FadeOut(spriteRenderer, fade, time);
    }
    public IEnumerator DontAtackable(float time)
    {
        isAtackable = false;
        yield return new WaitForSeconds(time);
        isAtackable = true;

    }
    public void ResetHealth()
    {
        currentHealth = stats.health.Value;
    }


}
