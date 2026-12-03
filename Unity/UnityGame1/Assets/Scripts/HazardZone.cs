using System.Collections;
using UnityEngine;

public class HazardZone : MonoBehaviour
{
    [Header("Ustawienia obrażeń")]
    [SerializeField] private int damageAmount = 20;
    [SerializeField] private float damageInterval = 2f;
    [SerializeField] private GameObject hitEffectPrefab;

    private Coroutine damageCoroutine;
    private PlayerHealth targetHealth;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerHealth health = other.GetComponent<PlayerHealth>() ?? other.GetComponentInParent<PlayerHealth>();
        if (health == null) return;

        targetHealth = health;
        if (damageCoroutine == null)
        {
            damageCoroutine = StartCoroutine(DamageRoutine());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        StopDamageRoutine();
    }

    private IEnumerator DamageRoutine()
    {
        while (targetHealth != null && targetHealth.gameObject.activeInHierarchy && targetHealth.currentHealth > 0)
        {
            targetHealth.TakeDamage(damageAmount);

            if (hitEffectPrefab != null)
            {
                Instantiate(hitEffectPrefab, targetHealth.transform.position, Quaternion.identity);
            }

            yield return new WaitForSeconds(damageInterval);
        }

        damageCoroutine = null;
    }

    private void StopDamageRoutine()
    {
        if (damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
        }
        targetHealth = null;
    }

    private void OnDisable()
    {
        StopDamageRoutine();
    }
}