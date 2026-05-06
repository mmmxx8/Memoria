using UnityEngine;
using TMPro;

public class ClassRoomClue : MonoBehaviour
{
    public TMP_InputField inputField;

    public int correctAnswer = 20;

    [Header("Panels")]
    public GameObject puzzlePanel;
    public GameObject correctPanel;
    public GameObject wrongPanel;
    public GameObject tryAgainPanel;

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
    }

    public void ShowTimeEndedLose()
    {
        HideAllPanels();

        wrongPanel.SetActive(true);
        GameManager.Instance.LoseGame();
    }

    public void OpenPuzzle()
    {
        Debug.Log("UI Opened Successfully!");
        if (GameManager.Instance.IsGameEnded()) return;

        HideAllPanels();
        puzzlePanel.SetActive(true);
    }

    void HideAllPanels()
    {
        puzzlePanel.SetActive(false);
        correctPanel.SetActive(false);
        wrongPanel.SetActive(false);
        tryAgainPanel.SetActive(false);
    }
}