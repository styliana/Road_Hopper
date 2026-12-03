using UnityEngine;

// Kod ze starego Lab 3 został zakomentowany zgodnie z poleceniem.
// Pusta klasa pozostała celowo, aby obiekty ukryte na scenie nie zgłaszały błędu Missing Script.
public class MenuController : MonoBehaviour
{
/*
    [Header("Panele i przyciski UI")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject openMenuButton;
    [SerializeField] private TMP_Text settingsInfoText;

    [Header("Dodatkowe opcje")]
    [SerializeField] private bool pauseGameWhenMenuOpen = false;
    [SerializeField] private bool allowEscapeKey = true;

    private void Awake()
    {
        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("MenuController: przypisz pole Menu Panel w Inspectorze.", this);
        }

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        if (openMenuButton != null)
        {
            openMenuButton.SetActive(true);
        }
    }

    private void Update()
    {
        if (!allowEscapeKey || Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (settingsPanel != null && settingsPanel.activeSelf)
            {
                CloseSettings();
            }
            else
            {
                ToggleMenu();
            }
        }
    }

    public void OpenMenu()
    {
        SetMenuOpen(true);
    }

    public void CloseMenu()
    {
        SetMenuOpen(false);
    }

    public void ToggleMenu()
    {
        if (menuPanel == null)
        {
            return;
        }

        SetMenuOpen(!menuPanel.activeSelf);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }

        if (settingsInfoText != null)
        {
            settingsInfoText.text = "Ustawienia otwarte";
        }

        Debug.Log("Otwarto ustawienia.");
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        Debug.Log("Zamknięto ustawienia.");
    }

    public void ToggleSettings()
    {
        if (settingsPanel == null)
        {
            Debug.Log("Kliknięto przycisk Ustawienia (brak przypisanego Settings Panel).");
            return;
        }

        if (settingsPanel.activeSelf)
        {
            CloseSettings();
        }
        else
        {
            OpenSettings();
        }
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }

    private void SetMenuOpen(bool isOpen)
    {
        if (menuPanel == null)
        {
            Debug.LogError("MenuController: przypisz pole Menu Panel w Inspectorze.", this);
            return;
        }

        menuPanel.SetActive(isOpen);

        if (!isOpen && settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        if (openMenuButton != null)
        {
            openMenuButton.SetActive(!isOpen);
        }

        if (pauseGameWhenMenuOpen)
        {
            Time.timeScale = isOpen ? 0f : 1f;
        }
    }

    private void OnDestroy()
    {
        if (pauseGameWhenMenuOpen)
        {
            Time.timeScale = 1f;
        }
    }
*/
}
