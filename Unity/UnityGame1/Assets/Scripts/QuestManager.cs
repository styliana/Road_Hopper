using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum QuestState
{
    NotStarted,
    InProgress,
    ReadyToTurnIn,
    Completed
}

/// <summary>
/// Zarządza zadaniem zbierania przedmiotów zlecanym przez NPC (Ocena 5.0).
/// Tworzy przedmioty przez Instantiate(), aktualizuje postęp na Canvasie i zapisuje ukończenie w PlayerPrefs.
/// </summary>
public class QuestManager : MonoBehaviour
{
    [Header("Konfiguracja zadania")]
    [SerializeField] private string questPrefsKey = "QuestCompleted_NPC2";
    [SerializeField] private GameObject questItemPrefab;
    [SerializeField] private int requiredCount = 5;
    [Tooltip("Zaznacz, jeśli zadanie ma się resetować automatycznie przy każdym uruchomieniu gry (uwaga: do zaliczenia 5.0 z PlayerPrefs powinno być odznaczone).")]
    [SerializeField] private bool resetProgressOnStart = false;

    [Header("Miejsca pojawienia się przedmiotów")]
    [Tooltip("Opcjonalne obiekty Transform wskazujące pozycje spawnu. Jeśli puste, użyte zostaną domyślne współrzędne poniżej.")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Vector2[] fallbackSpawnPositions = new Vector2[]
    {
        new Vector2(-5.0f, -2.2f),
        new Vector2(-2.9f, 0.1f),
        new Vector2(1.65f, -0.7f),
        new Vector2(4.2f, -2.2f),
        new Vector2(7.2f, -2.2f)
    };
    [SerializeField] private int spawnedItemSortingOrder = 8;

    [Header("Interfejs postępu na Canvasie")]
    [SerializeField] private TMP_Text questProgressText;

    [Header("Dźwięk zebrania przedmiotu (opcjonalnie)")]
    [SerializeField] private AudioSource effectsSource;
    [SerializeField] private AudioClip pickupSound;

    private readonly List<GameObject> spawnedItems = new List<GameObject>();
    private int collectedCount;

    public QuestState State { get; private set; } = QuestState.NotStarted;
    public int CollectedCount => collectedCount;
    public int RequiredCount => requiredCount;
    public bool IsInProgress => State == QuestState.InProgress;
    public bool IsReadyToTurnIn => State == QuestState.ReadyToTurnIn;
    public bool IsCompleted => State == QuestState.Completed;

    private void Awake()
    {
        if (resetProgressOnStart)
        {
            PlayerPrefs.DeleteKey(questPrefsKey);
            PlayerPrefs.Save();
            State = QuestState.NotStarted;
        }
        else if (PlayerPrefs.GetInt(questPrefsKey, 0) == 1)
        {
            State = QuestState.Completed;
        }

        if (questProgressText != null)
        {
            questProgressText.gameObject.SetActive(false);
        }
    }

    public void StartQuest()
    {
        if (State != QuestState.NotStarted)
        {
            return;
        }

        if (questItemPrefab == null)
        {
            Debug.LogError("QuestManager: przypisz Quest Item Prefab w Inspectorze.", this);
            return;
        }

        ClearSpawnedItems();
        collectedCount = 0;
        State = QuestState.InProgress;

        for (int i = 0; i < requiredCount; i++)
        {
            Vector3 spawnPos = ResolveClearSpawnPosition(GetSpawnPosition(i));
            GameObject spawned = Instantiate(questItemPrefab, spawnPos, Quaternion.identity);

            SpriteRenderer sr = spawned.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sortingOrder < spawnedItemSortingOrder)
            {
                sr.sortingOrder = spawnedItemSortingOrder;
            }

            QuestItem questItem = spawned.GetComponent<QuestItem>();
            if (questItem == null)
            {
                // Zabezpieczenie: gdyby użyto prefaba bez skryptu QuestItem (np. zwykłego Coin),
                // wyłączamy Collectible i dodajemy QuestItem automatycznie.
                Collectible oldCollectible = spawned.GetComponent<Collectible>();
                if (oldCollectible != null)
                {
                    oldCollectible.enabled = false;
                }

                questItem = spawned.AddComponent<QuestItem>();
            }

            questItem.Initialize(this);
            spawnedItems.Add(spawned);
        }

        RefreshProgressUI();
    }

    public void RegisterItemCollected()
    {
        if (State != QuestState.InProgress)
        {
            return;
        }

        collectedCount++;

        if (effectsSource != null && pickupSound != null)
        {
            effectsSource.PlayOneShot(pickupSound);
        }

        if (collectedCount >= requiredCount)
        {
            collectedCount = requiredCount;
            State = QuestState.ReadyToTurnIn;
        }

        RefreshProgressUI();
    }

    public void CompleteQuest()
    {
        State = QuestState.Completed;
        PlayerPrefs.SetInt(questPrefsKey, 1);
        PlayerPrefs.Save();
        RefreshProgressUI();
    }

    public void ResetQuest()
    {
        PlayerPrefs.DeleteKey(questPrefsKey);
        PlayerPrefs.Save();

        ClearSpawnedItems();
        collectedCount = 0;
        State = QuestState.NotStarted;
        RefreshProgressUI();
    }

    public void RestartQuest()
    {
        ResetQuest();
        StartQuest();
    }

    private void RefreshProgressUI()
    {
        if (questProgressText == null)
        {
            return;
        }

        switch (State)
        {
            case QuestState.InProgress:
                questProgressText.gameObject.SetActive(true);
                questProgressText.text = $"Zebrano: {collectedCount}/{requiredCount}";
                break;

            case QuestState.ReadyToTurnIn:
                questProgressText.gameObject.SetActive(true);
                questProgressText.text = $"Zebrano: {collectedCount}/{requiredCount} (Wróć do NPC!)";
                break;

            case QuestState.Completed:
                questProgressText.gameObject.SetActive(true);
                questProgressText.text = "Zadanie ukończone!";
                break;

            default:
                questProgressText.gameObject.SetActive(false);
                break;
        }
    }

    private Vector3 ResolveClearSpawnPosition(Vector3 pos)
    {
        // Jeśli pozycja spawnu wypada wewnątrz stałej przeszkody (np. platformy Square lub box),
        // automatycznie podnosimy monetę ponad ten obiekt, aby była widoczna i osiągalna.
        for (int attempt = 0; attempt < 4; attempt++)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(pos, 0.3f);
            float highestObstacleTop = float.NegativeInfinity;

            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i] != null && !hits[i].isTrigger && !hits[i].CompareTag("Player"))
                {
                    if (hits[i].bounds.max.y > highestObstacleTop)
                    {
                        highestObstacleTop = hits[i].bounds.max.y;
                    }
                }
            }

            if (float.IsNegativeInfinity(highestObstacleTop))
            {
                break;
            }

            pos.y = highestObstacleTop + 0.55f;
        }

        return pos;
    }

    private Vector3 GetSpawnPosition(int index)
    {
        if (spawnPoints != null && index < spawnPoints.Length && spawnPoints[index] != null)
        {
            return spawnPoints[index].position;
        }

        if (fallbackSpawnPositions != null && fallbackSpawnPositions.Length > 0)
        {
            Vector2 pos = fallbackSpawnPositions[index % fallbackSpawnPositions.Length];
            return new Vector3(pos.x, pos.y, 0f);
        }

        return new Vector3(-4f + index * 2f, -1.7f, 0f);
    }

    private void ClearSpawnedItems()
    {
        for (int i = 0; i < spawnedItems.Count; i++)
        {
            if (spawnedItems[i] != null)
            {
                Destroy(spawnedItems[i]);
            }
        }
        spawnedItems.Clear();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        for (int i = 0; i < requiredCount; i++)
        {
            Gizmos.DrawWireSphere(GetSpawnPosition(i), 0.35f);
        }
    }
}
