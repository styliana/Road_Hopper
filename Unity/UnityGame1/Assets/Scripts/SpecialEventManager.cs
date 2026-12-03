using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SpecialEventManager : MonoBehaviour
{
    [Header("Trigger zdarzenia (co 10s na 3s)")]
    [SerializeField] private GameObject triggerPrefab;
    [SerializeField] private float triggerSpawnInterval = 10f;
    [SerializeField] private float triggerActiveDuration = 3f;
    [SerializeField] private Vector2 triggerAreaMin = new Vector2(-7f, -2.2f);
    [SerializeField] private Vector2 triggerAreaMax = new Vector2(7f, 1.5f);

    [Header("Spadające przedmioty")]
    [SerializeField] private GameObject fallingObjectPrefab;
    [SerializeField] private float eventDuration = 10f;
    [SerializeField] private float fallSpawnInterval = 0.5f;
    [SerializeField] private float fallMinX = -8f;
    [SerializeField] private float fallMaxX = 8f;
    [SerializeField] private float fallSpawnY = 5.5f;

    [Header("UI na Canvasie")]
    [SerializeField] private TMP_Text eventTimerText;

    private readonly List<GameObject> activeFallingObjects = new List<GameObject>();
    private GameObject activeTrigger;
    private Coroutine spawnFallingCoroutine;
    private Coroutine eventDurationCoroutine;
    private bool isEventActive;

    private void Awake()
    {
        if (eventTimerText != null)
        {
            eventTimerText.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError("SpecialEventManager: przypisz pole Event Timer Text w Inspectorze.", this);
        }
    }

    private void Start()
    {
        StartCoroutine(TriggerCycleRoutine());
    }

    private IEnumerator TriggerCycleRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(triggerSpawnInterval);

            while (isEventActive)
            {
                yield return null;
            }

            if (triggerPrefab == null)
            {
                Debug.LogWarning("SpecialEventManager: przypisz Trigger Prefab w Inspectorze.", this);
                continue;
            }

            Vector3 randomPosition = new Vector3(
                Random.Range(Mathf.Min(triggerAreaMin.x, triggerAreaMax.x), Mathf.Max(triggerAreaMin.x, triggerAreaMax.x)),
                Random.Range(Mathf.Min(triggerAreaMin.y, triggerAreaMax.y), Mathf.Max(triggerAreaMin.y, triggerAreaMax.y)),
                0f
            );

            activeTrigger = Instantiate(triggerPrefab, randomPosition, Quaternion.identity);

            float elapsed = 0f;
            while (elapsed < triggerActiveDuration && activeTrigger != null && !isEventActive)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            if (activeTrigger != null)
            {
                Destroy(activeTrigger);
                activeTrigger = null;
            }
        }
    }

    public void StartSpecialEvent()
    {
        if (isEventActive)
        {
            return;
        }

        if (fallingObjectPrefab == null)
        {
            Debug.LogError("SpecialEventManager: przypisz Falling Object Prefab w Inspectorze.", this);
            return;
        }

        isEventActive = true;
        activeTrigger = null;

        spawnFallingCoroutine = StartCoroutine(SpawnFallingObjectsRoutine());
        eventDurationCoroutine = StartCoroutine(EventDurationRoutine());
    }

    private IEnumerator SpawnFallingObjectsRoutine()
    {
        while (isEventActive)
        {
            float randomX = Random.Range(Mathf.Min(fallMinX, fallMaxX), Mathf.Max(fallMinX, fallMaxX));
            Vector3 spawnPosition = new Vector3(randomX, fallSpawnY, 0f);

            GameObject spawnedObject = Instantiate(fallingObjectPrefab, spawnPosition, Quaternion.identity);
            activeFallingObjects.Add(spawnedObject);

            yield return new WaitForSeconds(fallSpawnInterval);
        }
    }

    private IEnumerator EventDurationRoutine()
    {
        float remainingTime = eventDuration;

        if (eventTimerText != null)
        {
            eventTimerText.gameObject.SetActive(true);
        }

        while (remainingTime > 0f)
        {
            if (eventTimerText != null)
            {
                eventTimerText.text = "Zdarzenie: " + remainingTime.ToString("F1") + " s";
            }

            yield return null;
            remainingTime -= Time.deltaTime;
        }

        EndSpecialEvent();
    }

    private void EndSpecialEvent()
    {
        isEventActive = false;

        if (spawnFallingCoroutine != null)
        {
            StopCoroutine(spawnFallingCoroutine);
            spawnFallingCoroutine = null;
        }

        for (int i = 0; i < activeFallingObjects.Count; i++)
        {
            if (activeFallingObjects[i] != null)
            {
                Destroy(activeFallingObjects[i]);
            }
        }
        activeFallingObjects.Clear();

        if (eventTimerText != null)
        {
            eventTimerText.gameObject.SetActive(false);
        }

        eventDurationCoroutine = null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 triggerCenter = new Vector3(
            (triggerAreaMin.x + triggerAreaMax.x) * 0.5f,
            (triggerAreaMin.y + triggerAreaMax.y) * 0.5f,
            0f
        );
        Vector3 triggerSize = new Vector3(
            Mathf.Abs(triggerAreaMax.x - triggerAreaMin.x),
            Mathf.Abs(triggerAreaMax.y - triggerAreaMin.y),
            0f
        );
        Gizmos.DrawWireCube(triggerCenter, triggerSize);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(fallMinX, fallSpawnY, 0f), new Vector3(fallMaxX, fallSpawnY, 0f));
    }
}
