// using UnityEngine;
// using TMPro;
// using UnityEngine.UI;

// public class Timer : MonoBehaviour
// {
//     public float timeRemaining = 60f;
//     public float speed = 1f;

//     public TextMeshProUGUI timerText;
//     public Image redOverlay;

//     private Color originalColor;
//     private bool isRunning = true;

//     void Start()
//     {
//         originalColor = timerText.color;

//         if (redOverlay != null)
//             redOverlay.color = new Color(1, 0, 0, 0);
//     }

//     void Update()
//     {
//         if (!isRunning || GameManager.Instance.IsGameEnded()) return;

//         if (timeRemaining > 0)
//         {
//             timeRemaining -= Time.deltaTime * speed;
//             UpdateUI();
//         }
//         else
//         {
//             StopTimer();
//             GameManager.Instance.LoseGame();
//         }

//         UpdateRed();
//     }

//     void UpdateUI()
//     {
//         timerText.text = Mathf.Ceil(timeRemaining).ToString();

//         timerText.color = (timeRemaining <= 10f)
//             ? Color.red
//             : originalColor;
//     }

//     void UpdateRed()
//     {
//         if (redOverlay == null) return;

//         float targetAlpha = (timeRemaining <= 10f) ? 0.4f : 0f;

//         Color c = redOverlay.color;
//         c.a = Mathf.Lerp(c.a, targetAlpha, Time.deltaTime * 2f);
//         redOverlay.color = c;
//     }

//     public void AddPenaltySpeed(float amount)
//     {
//         speed += amount;
//     }

//     public void StopTimer()
//     {
//         isRunning = false;
//     }
// }


// // using UnityEngine;
// // using TMPro;
// // using UnityEngine.UI;

// // public class Timer : MonoBehaviour
// // {
// //     [Header("Timer")]
// //     public float timeRemaining = 60f;
// //     public float speed = 1f;
// //     public TextMeshProUGUI timerText;

// //     [Header("Red Screen Only")]
// //     public Image redOverlay;

// //     private Color originalColor;
// //     private bool isRunning = true;

// //     void Start()
// //     {
// //         originalColor = timerText.color;

// //         if (redOverlay != null)
// //             redOverlay.color = new Color(1, 0, 0, 0);
// //     }

// //     void Update()
// //     {
// //         if (!isRunning || GameManager.Instance.IsGameEnded()) return;

// //         if (timeRemaining > 0)
// //         {
// //             timeRemaining -= Time.deltaTime * speed;
// //             UpdateUI();
// //         }
// //         else
// //         {
// //             timeRemaining = 0;
// //             StopTimer();
// //             GameManager.Instance.LoseGame();
// //         }

// //         UpdateRedEffect();
// //     }

// //     void UpdateUI()
// //     {
// //         timerText.text = Mathf.Ceil(timeRemaining).ToString();

// //         timerText.color = (timeRemaining <= 10f)
// //             ? Color.red
// //             : originalColor;
// //     }

// //     void UpdateRedEffect()
// //     {
// //         if (redOverlay == null) return;

// //         float targetAlpha = (timeRemaining <= 10f) ? 0.4f : 0f;

// //         Color c = redOverlay.color;
// //         c.a = Mathf.Lerp(c.a, targetAlpha, Time.deltaTime * 2f);
// //         redOverlay.color = c;
// //     }

// //     public void StopTimer()
// //     {
// //         isRunning = false;
// //     }
// // }



// // // using UnityEngine;
// // // using TMPro;

// // // public class Timer : MonoBehaviour
// // // {
// // //     public float timeRemaining = 60f;
// // //     public float speed = 1f;
// // //     public TextMeshProUGUI timerText;

// // //     public bool isRunning = true;

// // //     private Color originalColor;

// // //     void Start()
// // //     {
// // //         originalColor = timerText.color;
// // //     }

// // //     void Update()
// // //     {
// // //         if (!isRunning || GameManager.Instance.IsGameEnded()) return;

// // //         if (timeRemaining > 0)
// // //         {
// // //             timeRemaining -= Time.deltaTime * speed;
// // //             UpdateUI();
// // //         }
// // //         else
// // //         {
// // //             timeRemaining = 0;
// // //             isRunning = false;

// // //             GameManager.Instance.LoseGame();
// // //         }
// // //     }

// // //     void UpdateUI()
// // //     {
// // //         timerText.text = Mathf.Ceil(timeRemaining).ToString();

// // //         timerText.color = (timeRemaining <= 10f) ? Color.red : originalColor;
// // //     }

// // //     public void StopTimer()
// // //     {
// // //         isRunning = false;
// // //     }
// // // }



// // // // using UnityEngine;
// // // // using TMPro;

// // // // public class Timer : MonoBehaviour
// // // // {
// // // //     public float timeRemaining = 60f;
// // // //     public float speed = 1f;
// // // //     public TextMeshProUGUI timerText;

// // // //     public ClassRoomClue clue;

// // // //     public bool isRunning = true;

// // // //     private Color originalColor;

// // // //     void Start()
// // // //     {
// // // //         // store original text color
// // // //         originalColor = timerText.color;
// // // //     }

// // // //     void Update()
// // // //     {
// // // //         if (!isRunning) return;

// // // //         if (timeRemaining > 0)
// // // //         {
// // // //             timeRemaining -= Time.deltaTime * speed;
// // // //             timerText.text = Mathf.Ceil(timeRemaining).ToString();


// // // //             // 🎨 COLOR LOGIC
// // // //             if (timeRemaining <= 10f)
// // // //             {
// // // //                 timerText.color = Color.red;
// // // //             }
// // // //             else
// // // //             {
// // // //                 timerText.color = originalColor;
// // // //             }
// // // //         }
// // // //         else
// // // //         {
// // // //             timeRemaining = 0;
// // // //             timerText.text = "0";
// // // //             timerText.color = Color.red;

// // // //             isRunning = false;

// // // //             // ⏰ show wrong when time ends
// // // //             clue.puzzlePanel.SetActive(false);
// // // //             clue.wrongPanel.SetActive(true);

// // // //             clue.board.LockAsLost();
// // // //         }
// // // //     }
// // // // }


using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public float timeRemaining = 60f;
    public float speed = 1f;

    public TextMeshProUGUI timerText;
    public Image redOverlay;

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
        if (!isRunning || GameManager.Instance.IsGameEnded()) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime * speed;
            UpdateUI();
        }
        else
        {
            timeRemaining = 0;
            StopTimer();

            if (clue != null)
                clue.ShowTimeEndedLose();
        }

        UpdateRed();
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