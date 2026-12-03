using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FireLightFlicker : MonoBehaviour
{
    [SerializeField] private Light2D fireLight;
    [SerializeField] private float minIntensity = 0.7f;
    [SerializeField] private float maxIntensity = 1.2f;
    [SerializeField] private float flickerInterval = 0.1f;

    private void Awake()
    {
        if (fireLight == null)
        {
            fireLight = GetComponent<Light2D>();
        }
    }

    private IEnumerator Start()
    {
        if (fireLight == null)
        {
            Debug.LogError("FireLightFlicker: przypisz źródło światła Light2D w Inspectorze.", this);
            yield break;
        }

        while (true)
        {
            fireLight.intensity = Random.Range(minIntensity, maxIntensity);
            yield return new WaitForSeconds(flickerInterval);
        }
    }
}
