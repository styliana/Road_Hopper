using UnityEngine;

public class FallingObject : MonoBehaviour
{
    [Header("Obrażenia i efekt uderzenia")]
    [SerializeField] private int damage = 25;
    [SerializeField] private ParticleSystem hitEffectPrefab;
    [SerializeField] private float destroyBelowY = -6f;

    private bool hasHit;

    private void Update()
    {
        if (transform.position.y < destroyBelowY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleHit(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleHit(collision.gameObject);
    }

    private void HandleHit(GameObject otherObject)
    {
        if (hasHit || !otherObject.CompareTag("Player"))
        {
            return;
        }

        hasHit = true;

        PlayerHealth playerHealth = otherObject.GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            playerHealth = otherObject.GetComponentInParent<PlayerHealth>();
        }

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }

        if (hitEffectPrefab != null)
        {
            ParticleSystem effect = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            effect.Play();

            if (effect.main.stopAction != ParticleSystemStopAction.Destroy)
            {
                Destroy(effect.gameObject, effect.main.duration + effect.main.startLifetime.constantMax);
            }
        }

        Destroy(gameObject);
    }
}
