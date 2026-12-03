using System.Collections;
using UnityEngine;

public class RandomItemGenerator : MonoBehaviour
{
    [Header("Prefaby przedmiotów (minimum 3)")]
    [SerializeField] private GameObject[] itemPrefabs;

    [Header("Ustawienia czasu")]
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private float itemLifetime = 5f;

    [Header("Obszar pojawiania się przedmiotów")]
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-7.5f, -2.2f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(7.5f, 2.5f);

    private void Start()
    {
        if (itemPrefabs == null || itemPrefabs.Length == 0)
        {
            Debug.LogError("RandomItemGenerator: przypisz co najmniej 3 prefaby do tablicy Item Prefabs w Inspectorze.", this);
            return;
        }

        StartCoroutine(SpawnItemsRoutine());
    }

    private IEnumerator SpawnItemsRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            SpawnRandomItem();
        }
    }

    private void SpawnRandomItem()
    {
        int randomIndex = Random.Range(0, itemPrefabs.Length);
        GameObject selectedPrefab = itemPrefabs[randomIndex];

        if (selectedPrefab == null)
        {
            Debug.LogWarning("RandomItemGenerator: jeden z elementów w Item Prefabs jest pusty (null).", this);
            return;
        }

        float randomX = Random.Range(Mathf.Min(spawnAreaMin.x, spawnAreaMax.x), Mathf.Max(spawnAreaMin.x, spawnAreaMax.x));
        float randomY = Random.Range(Mathf.Min(spawnAreaMin.y, spawnAreaMax.y), Mathf.Max(spawnAreaMin.y, spawnAreaMax.y));
        Vector3 spawnPosition = new Vector3(randomX, randomY, 0f);

        GameObject spawnedItem = Instantiate(selectedPrefab, spawnPosition, Quaternion.identity);
        Destroy(spawnedItem, itemLifetime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 center = new Vector3(
            (spawnAreaMin.x + spawnAreaMax.x) * 0.5f,
            (spawnAreaMin.y + spawnAreaMax.y) * 0.5f,
            0f
        );
        Vector3 size = new Vector3(
            Mathf.Abs(spawnAreaMax.x - spawnAreaMin.x),
            Mathf.Abs(spawnAreaMax.y - spawnAreaMin.y),
            0f
        );
        Gizmos.DrawWireCube(center, size);
    }
}
