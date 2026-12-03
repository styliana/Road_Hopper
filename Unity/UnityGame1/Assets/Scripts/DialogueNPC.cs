using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Obsługuje system dialogów z NPC:
/// - Podstawowy dialog + dźwięk wypowiedzi + zapis PlayerPrefs (Lab 4 / Ocena 3.0)
/// - Rozgałęzione decyzje na 2 przyciskach z blokadą klawisza E (Ocena 4.0)
/// - System zadania zlecanego przez NPC z zapisem ukończenia w PlayerPrefs (Ocena 5.0)
/// </summary>
public class DialogueNPC : MonoBehaviour
{
    [Header("Identyfikator NPC (unikalny dla zapisu PlayerPrefs)")]
    [SerializeField] private string npcId = "NPC1";

    [Header("Elementy interfejsu dialogowego")]
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    [Header("Dźwięk wypowiedzi NPC")]
    public AudioSource effectsSource;
    public AudioClip dialogueSound;

    [Header("Wypowiedzi podstawowe (min. 3)")]
    public string[] dialogueLines;
    [SerializeField] private string alreadyTalkedMessage = "Już rozmawialiśmy!";

    [Header("Wybór odpowiedzi (Ocena 4.0)")]
    [SerializeField] private bool enableChoices = false;
    [SerializeField] private GameObject choicePanel;
    [SerializeField] private Button choiceButton1;
    [SerializeField] private TMP_Text choiceButton1Text;
    [SerializeField] private string choice1Label = "Pomogę Ci";
    [SerializeField] private string[] choice1ResponseLines;
    [SerializeField] private string choice1RememberedMessage = "";

    [SerializeField] private Button choiceButton2;
    [SerializeField] private TMP_Text choiceButton2Text;
    [SerializeField] private string choice2Label = "Nie tym razem";
    [SerializeField] private string[] choice2ResponseLines;
    [SerializeField] private string choice2RememberedMessage = "";

    [Header("System zadania zlecanego (Ocena 5.0)")]
    [SerializeField] private bool isQuestGiver = false;
    [SerializeField] private QuestManager questManager;
    [SerializeField] private string questInProgressMessage = "Zbierz wszystkie przedmioty i wróć do mnie!";
    [SerializeField] private string[] questCompleteLines = new string[]
    {
        "Brawo! Zebrałeś wszystkie 5 przedmiotów.",
        "Zadanie ukończone. Dziękuję za pomoc!"
    };
    [SerializeField] private string questAlreadyCompletedMessage = "Dziękuję raz jeszcze! Zadanie zostało już ukończone.";
    [SerializeField] private bool allowRepeatCompletedQuest = true;
    [SerializeField] private string repeatQuestLabel = "Powtórz zadanie";
    [SerializeField] private string declineRepeatLabel = "Nie, dziękuję";

    [Header("Testowanie zapisu")]
    [SerializeField] private bool allowResetWithRKey = true;

    private static DialogueNPC activeNpc;

    private string[] activeLines;
    private int currentLine = 0;
    private bool playerNearby = false;
    private bool dialogueActive = false;
    private bool waitingForChoice = false;
    private bool inBranchLines = false;
    private bool closeAfterSingleLine = false;
    private bool completingQuestOnFinish = false;
    private int chosenOption = 0;

    public bool ConversationFinished { get; private set; }

    private string EffectiveNpcId => string.IsNullOrWhiteSpace(npcId) ? gameObject.name : npcId.Trim();
    private string FinishedPrefsKey => "ConversationFinished_" + EffectiveNpcId;
    private string ChoicePrefsKey => "ConversationChoice_" + EffectiveNpcId;
    private bool UsesChoices => enableChoices || isQuestGiver;

    private void Start()
    {
        if (isQuestGiver && questManager == null)
        {
            questManager = FindAnyObjectByType<QuestManager>();
        }

        ConversationFinished = PlayerPrefs.GetInt(FinishedPrefsKey, 0) == 1;
        chosenOption = PlayerPrefs.GetInt(ChoicePrefsKey, 0);

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        HideChoices();
    }

    private void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (allowResetWithRKey && Keyboard.current.rKey.wasPressedThisFrame)
        {
            ResetDialogue();
        }

        if (!playerNearby)
        {
            return;
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!dialogueActive)
            {
                StartDialogue();
            }
            else if (!waitingForChoice)
            {
                NextLine();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            if (dialogueActive)
            {
                CloseDialogue();
            }
        }
    }

    private void StartDialogue()
    {
        if (activeNpc != null && activeNpc != this)
        {
            return;
        }

        if (dialoguePanel == null || dialogueText == null)
        {
            Debug.LogError("DialogueNPC: przypisz Dialogue Panel oraz Dialogue Text w Inspectorze.", this);
            return;
        }

        if (isQuestGiver && questManager == null)
        {
            questManager = FindAnyObjectByType<QuestManager>();
        }

        activeNpc = this;
        dialogueActive = true;
        waitingForChoice = false;
        inBranchLines = false;
        closeAfterSingleLine = false;
        completingQuestOnFinish = false;
        currentLine = 0;

        HideChoices();
        dialoguePanel.SetActive(true);

        if (isQuestGiver && questManager != null)
        {
            if (questManager.IsCompleted)
            {
                if (allowRepeatCompletedQuest && choiceButton1 != null && choiceButton2 != null)
                {
                    dialogueText.text = questAlreadyCompletedMessage;
                    PlayDialogueSound();
                    ShowButtons(
                        repeatQuestLabel,
                        declineRepeatLabel,
                        OnRepeatQuestAccepted,
                        CloseDialogue
                    );
                }
                else
                {
                    ShowSingleMessage(questAlreadyCompletedMessage);
                }
                return;
            }

            if (questManager.IsReadyToTurnIn)
            {
                completingQuestOnFinish = true;
                inBranchLines = true;
                activeLines = (questCompleteLines != null && questCompleteLines.Length > 0)
                    ? questCompleteLines
                    : new[] { "Zadanie ukończone! Dziękuję!" };
                ShowLine();
                return;
            }

            if (questManager.IsInProgress)
            {
                ShowSingleMessage($"{questInProgressMessage} ({questManager.CollectedCount}/{questManager.RequiredCount})");
                return;
            }
        }

        if (!isQuestGiver && ConversationFinished)
        {
            ShowSingleMessage(GetRememberedConversationMessage());
            return;
        }

        if (dialogueLines == null || dialogueLines.Length == 0)
        {
            if (UsesChoices)
            {
                ShowChoices();
            }
            else
            {
                CloseDialogue();
            }
            return;
        }

        activeLines = dialogueLines;
        ShowLine();
    }

    private void NextLine()
    {
        if (waitingForChoice)
        {
            return;
        }

        if (closeAfterSingleLine)
        {
            CloseDialogue();
            return;
        }

        currentLine++;

        if (activeLines != null && currentLine < activeLines.Length)
        {
            ShowLine();
            return;
        }

        if (!inBranchLines && UsesChoices)
        {
            ShowChoices();
            return;
        }

        if (completingQuestOnFinish)
        {
            if (questManager != null)
            {
                questManager.CompleteQuest();
            }

            SaveConversationFinished(0);
            CloseDialogue();
            return;
        }

        if (isQuestGiver)
        {
            // Po przyjęciu lub odrzuceniu zadania zamykamy okno bez oznaczania rozmowy jako zakończonej,
            // aby gracz mógł wrócić oddać zadanie (albo przyjąć je po wcześniejszym odrzuceniu).
            CloseDialogue();
            return;
        }

        SaveConversationFinished(chosenOption);
        CloseDialogue();
    }

    private void ShowLine()
    {
        if (activeLines == null || currentLine < 0 || currentLine >= activeLines.Length)
        {
            return;
        }

        dialogueText.text = activeLines[currentLine];
        PlayDialogueSound();
    }

    private void ShowSingleMessage(string message)
    {
        closeAfterSingleLine = true;
        dialogueText.text = message;
        PlayDialogueSound();
    }

    private void PlayDialogueSound()
    {
        if (effectsSource != null && dialogueSound != null)
        {
            effectsSource.PlayOneShot(dialogueSound);
        }
    }

    private void ShowChoices()
    {
        ShowButtons(
            choice1Label,
            choice2Label,
            () => OnChoiceSelected(1),
            () => OnChoiceSelected(2)
        );
    }

    private void ShowButtons(
        string label1,
        string label2,
        UnityEngine.Events.UnityAction onFirstClick,
        UnityEngine.Events.UnityAction onSecondClick)
    {
        if (choiceButton1 == null || choiceButton2 == null)
        {
            Debug.LogError("DialogueNPC: przypisz Choice Button 1 oraz Choice Button 2 w Inspectorze.", this);
            CloseDialogue();
            return;
        }

        waitingForChoice = true;

        if (choicePanel != null)
        {
            choicePanel.SetActive(true);
        }

        choiceButton1.gameObject.SetActive(true);
        choiceButton2.gameObject.SetActive(true);

        if (choiceButton1Text != null)
        {
            choiceButton1Text.text = label1;
        }

        if (choiceButton2Text != null)
        {
            choiceButton2Text.text = label2;
        }

        choiceButton1.onClick.RemoveAllListeners();
        choiceButton2.onClick.RemoveAllListeners();
        choiceButton1.onClick.AddListener(onFirstClick);
        choiceButton2.onClick.AddListener(onSecondClick);
    }

    private void OnRepeatQuestAccepted()
    {
        if (!dialogueActive || !waitingForChoice)
        {
            return;
        }

        waitingForChoice = false;
        HideChoices();

        PlayerPrefs.DeleteKey(FinishedPrefsKey);
        PlayerPrefs.Save();
        ConversationFinished = false;

        if (questManager != null)
        {
            questManager.RestartQuest();
        }

        inBranchLines = true;
        if (choice1ResponseLines != null && choice1ResponseLines.Length > 0)
        {
            activeLines = choice1ResponseLines;
            currentLine = 0;
            ShowLine();
        }
        else
        {
            CloseDialogue();
        }
    }

    private void HideChoices()
    {
        if (choiceButton1 != null)
        {
            choiceButton1.onClick.RemoveAllListeners();
            if (choicePanel == null)
            {
                choiceButton1.gameObject.SetActive(false);
            }
        }

        if (choiceButton2 != null)
        {
            choiceButton2.onClick.RemoveAllListeners();
            if (choicePanel == null)
            {
                choiceButton2.gameObject.SetActive(false);
            }
        }

        if (choicePanel != null)
        {
            choicePanel.SetActive(false);
        }
    }

    private void OnChoiceSelected(int option)
    {
        if (!dialogueActive || !waitingForChoice)
        {
            return;
        }

        waitingForChoice = false;
        HideChoices();

        chosenOption = option;
        inBranchLines = true;

        if (isQuestGiver && option == 1 && questManager != null)
        {
            questManager.StartQuest();
        }

        string[] responseLines = option == 1 ? choice1ResponseLines : choice2ResponseLines;
        if (responseLines != null && responseLines.Length > 0)
        {
            activeLines = responseLines;
            currentLine = 0;
            ShowLine();
        }
        else
        {
            if (!isQuestGiver)
            {
                SaveConversationFinished(chosenOption);
            }
            CloseDialogue();
        }
    }

    private string GetRememberedConversationMessage()
    {
        if (chosenOption == 1 && !string.IsNullOrEmpty(choice1RememberedMessage))
        {
            return choice1RememberedMessage;
        }

        if (chosenOption == 2 && !string.IsNullOrEmpty(choice2RememberedMessage))
        {
            return choice2RememberedMessage;
        }

        return alreadyTalkedMessage;
    }

    private void SaveConversationFinished(int option)
    {
        ConversationFinished = true;
        PlayerPrefs.SetInt(FinishedPrefsKey, 1);
        PlayerPrefs.SetInt(ChoicePrefsKey, option);
        PlayerPrefs.Save();
    }

    private void CloseDialogue()
    {
        dialogueActive = false;
        waitingForChoice = false;
        inBranchLines = false;
        closeAfterSingleLine = false;
        completingQuestOnFinish = false;

        HideChoices();

        if (activeNpc == this)
        {
            activeNpc = null;
            if (dialoguePanel != null)
            {
                dialoguePanel.SetActive(false);
            }
        }
    }

    public void SetConversationFinished(bool finished)
    {
        ConversationFinished = finished;
        if (dialogueActive)
        {
            CloseDialogue();
        }
    }

    public void ResetDialogue()
    {
        PlayerPrefs.DeleteKey(FinishedPrefsKey);
        PlayerPrefs.DeleteKey(ChoicePrefsKey);
        PlayerPrefs.Save();

        ConversationFinished = false;
        chosenOption = 0;

        if (isQuestGiver && questManager != null)
        {
            questManager.ResetQuest();
        }

        if (dialogueActive)
        {
            CloseDialogue();
        }
    }
}
