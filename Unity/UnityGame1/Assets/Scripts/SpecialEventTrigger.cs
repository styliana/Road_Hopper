using UnityEngine;

public class SpecialEventTrigger : MonoBehaviour
{
    private SpecialEventManager eventManager;
    private bool triggered;

    private void Awake()
    {
        eventManager = FindAnyObjectByType<SpecialEventManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered || !other.CompareTag("Player"))
        {
            return;
        }

        triggered = true;

        if (eventManager == null)
        {
            eventManager = FindAnyObjectByType<SpecialEventManager>();
        }

        if (eventManager != null)
        {
            eventManager.StartSpecialEvent();
        }
        else
        {
            Debug.LogError("SpecialEventTrigger: na scenie brakuje obiektu ze skryptem SpecialEventManager.", this);
        }

        Destroy(gameObject);
    }
}
