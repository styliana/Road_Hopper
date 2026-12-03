using UnityEngine;

/// <summary>
/// Przedmiot do zebrania w ramach zadania zlecanego przez NPC (Ocena 5.0).
/// </summary>
public class QuestItem : MonoBehaviour
{
    [SerializeField] private float bobHeight = 0.12f;
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float rotationSpeed = 90f;

    private QuestManager questManager;
    private Vector3 startPosition;
    private float phase;
    private bool collected;

    public void Initialize(QuestManager manager)
    {
        questManager = manager;
    }

    private void Awake()
    {
        if (questManager == null)
        {
            questManager = FindAnyObjectByType<QuestManager>();
        }

        startPosition = transform.position;
        phase = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        if (collected)
        {
            return;
        }

        Vector3 position = startPosition;
        position.y += Mathf.Sin(Time.time * bobSpeed + phase) * bobHeight;
        transform.position = position;
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player"))
        {
            return;
        }

        collected = true;

        if (questManager == null)
        {
            questManager = FindAnyObjectByType<QuestManager>();
        }

        if (questManager != null)
        {
            questManager.RegisterItemCollected();
        }
        else
        {
            Debug.LogError("QuestItem: na scenie brakuje obiektu ze skryptem QuestManager.", this);
        }

        Destroy(gameObject);
    }
}
