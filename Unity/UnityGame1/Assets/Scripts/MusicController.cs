using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Steruje muzyką w tle (klawisz M wycisza/odcisza) i zapisuje ustawienie w PlayerPrefs.
/// </summary>
public class MusicController : MonoBehaviour
{
    private const string MusicMutedPrefsKey = "MusicMuted";

    public AudioSource musicSource;

    private void Start()
    {
        if (musicSource == null)
        {
            musicSource = GetComponent<AudioSource>();
        }

        if (musicSource == null)
        {
            Debug.LogError("MusicController: przypisz pole Music Source w Inspectorze.", this);
            return;
        }

        int muteValue = PlayerPrefs.GetInt(MusicMutedPrefsKey, 0);
        musicSource.mute = muteValue == 1;
    }

    private void Update()
    {
        if (Keyboard.current == null || musicSource == null)
        {
            return;
        }

        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            musicSource.mute = !musicSource.mute;

            PlayerPrefs.SetInt(MusicMutedPrefsKey, musicSource.mute ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
