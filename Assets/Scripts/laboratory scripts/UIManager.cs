using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Bottom Subtitle Settings")]
    public TextMeshProUGUI subtitleText;
    public GameObject subtitlePanel; 

    [Header("Top-Left Hint Settings")]
    public TextMeshProUGUI topLeftText;
    public GameObject topLeftPanel;

    [Header("Far-Top Radio Subtitles")]
    public TextMeshProUGUI radioSubtitleText;
    public GameObject radioSubtitlePanel;

    public void SetRadioSubtitle(string text)
    {
        if (radioSubtitleText != null) radioSubtitleText.text = text;
        if (radioSubtitlePanel != null) radioSubtitlePanel.SetActive(text != "");
    }
    void Awake() { Instance = this; }

    public void ShowMessage(string message)
    {
        subtitleText.text = message;
        if (subtitlePanel != null) subtitlePanel.SetActive(true);
    }

    public void ClearMessage()
    {
        subtitleText.text = "";
        if (subtitlePanel != null) subtitlePanel.SetActive(false);
    }

    public void ShowTopHint(string message)
    {
        if (topLeftText != null)
        {
            topLeftText.text = message;
            bool hasText = !string.IsNullOrEmpty(message);
            topLeftText.gameObject.SetActive(hasText);
            if (topLeftPanel != null) topLeftPanel.SetActive(hasText);
        }
    }
    public void ToggleTopHint(string message)
    {
        bool isCurrentlyShowingSameMessage = topLeftPanel != null &&
                                              topLeftPanel.activeSelf &&
                                              topLeftText.text == message;

        if (isCurrentlyShowingSameMessage)
        {
            ClearTopHint();
        }
        else
        {
            ShowTopHint(message);
        }
    }
    public void ClearTopHint()
    {
        topLeftText.text = "";
        if (topLeftPanel != null) topLeftPanel.SetActive(false);
    }
}