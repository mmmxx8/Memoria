using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public float timeRemaining = 60f;
    public float speed = 1f;

    public TextMeshProUGUI timerText;
    public Image redOverlay;

    [Header("Sounds")]
    public AudioSource footstepsAudio;
    private bool footstepsStarted = false;

    private Color originalColor;
    private bool isRunning = true;

    private ClassRoomClue clue;

    void Start()
    {
        originalColor = timerText.color;

        if (redOverlay != null)
            redOverlay.color = new Color(1, 0, 0, 0);

        clue = FindObjectOfType<ClassRoomClue>();
    }

    void Update()
    {
        UpdateRed();

        if (!isRunning || GameManager.Instance.IsGameEnded()) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime * speed;
            UpdateUI();
            if (timeRemaining <= 10f && !footstepsStarted)
            {
                if (footstepsAudio != null)
                {
                    footstepsAudio.Play();
                    footstepsStarted = true;
                }
            }
        }
        else
        {
            timeRemaining = 0;
            StopTimer();

            GameManager.Instance.LoseGame();
        }

    }

    void UpdateUI()
    {
        timerText.text = Mathf.Ceil(timeRemaining).ToString();

        timerText.color = (timeRemaining <= 10f)
            ? Color.red
            : originalColor;
    }

    void UpdateRed()
    {
        if (redOverlay == null) return;

        float targetAlpha = (timeRemaining <= 10f) ? 0.4f : 0f;

        Color c = redOverlay.color;
        c.a = Mathf.Lerp(c.a, targetAlpha, Time.deltaTime * 2f);
        redOverlay.color = c;
    }

    public void AddPenaltySpeed(float amount)
    {
        speed += amount;
    }

    public void StopTimer()
    {
        isRunning = false;
    }
}