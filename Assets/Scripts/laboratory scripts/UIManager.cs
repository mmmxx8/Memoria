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
        if (radioSubtitleText == null)
        {
            Debug.LogError("UI ERROR: radioSubtitleText is NOT assigned in the Inspector!");
            return;
        }

        // 1. Update the text
        radioSubtitleText.text = text;

        // 2. Force it ON
        radioSubtitleText.gameObject.SetActive(text != "");

        // 3. The "Ghost" Checks (Look at your Console for these)
        if (radioSubtitleText.color.a < 0.1f)
            Debug.LogWarning("UI WARNING: Your text color alpha is 0 (Transparent)!");

        if (radioSubtitleText.canvasRenderer.GetAlpha() < 0.1f)
            Debug.LogWarning("UI WARNING: A CanvasGroup or something else is making this invisible!");

        if (radioSubtitleText.transform.localScale == Vector3.zero)
            Debug.LogWarning("UI WARNING: The scale of your text is (0,0,0)!");

        // 4. Panel Logic (Safe check)
        if (radioSubtitlePanel != null)
        {
            radioSubtitlePanel.SetActive(text != "");
        }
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
        topLeftText.text = message;
        if (topLeftPanel != null) topLeftPanel.SetActive(true);
    }

    public void ClearTopHint()
    {
        topLeftText.text = "";
        if (topLeftPanel != null) topLeftPanel.SetActive(false);
    }
}