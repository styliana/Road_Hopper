using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private Transform animatedObject;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private string messageOnExit = "Opuściłeś strefę.";

    /* Kod ze starego Lab 3 zakomentowany:
    [Header("Instancjonowanie obiektów (Lab 3 - 5.0)")]
    [SerializeField] private GameObject[] objectsToSpawn;
    [SerializeField] private int spawnCount = 5;
    [SerializeField] private Transform spawnOrigin;
    [SerializeField] private Vector3 spawnStartOffset = new Vector3(-8f, 1.8f, 0f);
    [SerializeField] private Vector3 spawnSpacing = new Vector3(1.5f, 0f, 0f);
    [SerializeField] private bool useRandomObject = true;
    [SerializeField] private int selectedObjectIndex = 0;
    [SerializeField] private bool spawnOnlyOnce = true;

    private bool hasSpawned;
    */

    private bool playerInside;
    private Quaternion initialRotation;

    private void Awake()
    {
        if (scoreManager == null)
        {
            scoreManager = FindAnyObjectByType<ScoreManager>();
        }

        if (scoreManager == null)
        {
            Debug.LogError("TriggerZone wymaga obiektu ze skryptem ScoreManager.", this);
        }

        if (animatedObject != null)
        {
            initialRotation = animatedObject.rotation;
        }
    }

    private void Update()
    {
        if (playerInside && animatedObject != null)
        {
            animatedObject.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        playerInside = true;
        if (scoreManager != null)
        {
            scoreManager.SetMessage("Strefa aktywowana!");
        }

        // SpawnObjects();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        playerInside = false;
        if (animatedObject != null)
        {
            animatedObject.rotation = initialRotation;
        }

        if (scoreManager != null)
        {
            scoreManager.SetMessage(messageOnExit);
        }
    }

    /* Kod ze starego Lab 3 zakomentowany:
    public void SpawnObjects()
    {
        if (spawnOnlyOnce && hasSpawned)
        {
            return;
        }

        if (objectsToSpawn == null || objectsToSpawn.Length == 0)
        {
            Debug.LogWarning("TriggerZone: przypisz prefaby do tablicy Objects To Spawn w Inspectorze.", this);
            return;
        }

        int index = useRandomObject
            ? Random.Range(0, objectsToSpawn.Length)
            : Mathf.Clamp(selectedObjectIndex, 0, objectsToSpawn.Length - 1);

        GameObject prefabToSpawn = objectsToSpawn[index];
        if (prefabToSpawn == null)
        {
            Debug.LogWarning("TriggerZone: wybrany element w tablicy Objects To Spawn jest pusty (null).", this);
            return;
        }

        Vector3 basePosition = (spawnOrigin != null ? spawnOrigin.position : transform.position) + spawnStartOffset;

        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 spawnPosition = basePosition + spawnSpacing * i;
            Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
        }

        hasSpawned = true;
    }

    private void OnDrawGizmosSelected()
    {
        if (spawnCount <= 0)
        {
            return;
        }

        Gizmos.color = Color.cyan;
        Vector3 basePosition = (spawnOrigin != null ? spawnOrigin.position : transform.position) + spawnStartOffset;

        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 spawnPosition = basePosition + spawnSpacing * i;
            Gizmos.DrawWireSphere(spawnPosition, 0.35f);
        }
    }
    */
}
