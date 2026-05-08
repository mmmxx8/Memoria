using UnityEngine;
using TMPro;

public class ClassRoomClue : MonoBehaviour
{
    public TMP_InputField inputField;
    public int correctAnswer = 21;

    [Header("Panels")]
    public GameObject puzzlePanel;
    public GameObject correctPanel;
    public GameObject wrongPanel;
    public GameObject tryAgainPanel;

    [Header("UI To Hide")]
    public GameObject uiToHide;

    [Header("Player Control To Freeze")]
    public GameObject crosshair;
    public MonoBehaviour playerMovementScript;

    void Start()
    {
        HideAllPanels();
    }

    public void SubmitAnswer()
    {
        if (GameManager.Instance.IsGameEnded()) return;
        string cleanText = inputField.text.Replace("\u200B", "").Trim();
        int answer;

        if (!int.TryParse(cleanText, out answer))
        {
            ShowTryAgain();
            return;
        }

        if (answer == correctAnswer)
        {
            Debug.Log("Correct!");
            ShowCorrect();
        }
        else
        {
            Debug.Log("Wrong Number! Try Again.");
            ShowTryAgain();
        }
    }

    void ShowCorrect()
    {
        HideAllPanels();
        correctPanel.SetActive(true);

        FreezePlayer();
        if (uiToHide != null) uiToHide.SetActive(false);

        GameManager.Instance.WinGame();
    }

    void ShowTryAgain()
    {
        HideAllPanels();
        tryAgainPanel.SetActive(true);
        GameManager.Instance.timer.AddPenaltySpeed(1.5f);
        inputField.text = "";

        Invoke(nameof(EndTryAgainState), 1.5f);
    }

    void EndTryAgainState()
    {
        tryAgainPanel.SetActive(false);
        HideAllPanels();

        UnfreezePlayer();
    }

    public void ShowTimeEndedLose()
    {
        HideAllPanels();
        wrongPanel.SetActive(true);

        FreezePlayer(); 

        GameManager.Instance.LoseGame();
    }

    public void OpenPuzzle()
    {
        Debug.Log("UI Opened Successfully!");
        if (GameManager.Instance.IsGameEnded()) return;

        HideAllPanels();
        puzzlePanel.SetActive(true);

        FreezePlayer();
        if (uiToHide != null) uiToHide.SetActive(false);
    }

    void HideAllPanels()
    {
        puzzlePanel.SetActive(false);
        correctPanel.SetActive(false);
        wrongPanel.SetActive(false);
        tryAgainPanel.SetActive(false);
    }

    void FreezePlayer()
    {
        if (crosshair != null) crosshair.SetActive(false);
        if (playerMovementScript != null) playerMovementScript.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void UnfreezePlayer()
    {
        if (GameManager.Instance.IsGameEnded()) return;

        if (crosshair != null) crosshair.SetActive(true);
        if (playerMovementScript != null) playerMovementScript.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (uiToHide != null) uiToHide.SetActive(true);
    }
}