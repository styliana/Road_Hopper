using System.Collections;
using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI gameOverText;

    public bool IsDead => currentHealth <= 0;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }

        UpdateHPUI();
    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        currentHealth -= damage;
        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        UpdateHPUI();
        StartCoroutine(DamageFlash());

        if (rb != null)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 4f);
        }

        if (IsDead)
        {
            if (gameOverText != null)
            {
                gameOverText.gameObject.SetActive(true);
            }
            Time.timeScale = 0f;
        }
    }

    private IEnumerator DamageFlash()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.15f);
            spriteRenderer.color = Color.white;
        }
    }

    void UpdateHPUI()
    {
        if (hpText != null)
        {
            hpText.text = "HP: " + currentHealth;
        }
    }
}