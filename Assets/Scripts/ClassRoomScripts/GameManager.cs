// // using UnityEngine;

// // public class GameManager : MonoBehaviour
// // {
// //     public static GameManager Instance;

// //     [Header("References")]
// //     public Timer timer;
// //     public BoardClickTrigger board;
// //     public GameObject correctPanel;
// //     public GameObject wrongPanel;
// //     public GameObject zombie;

// //     private bool gameEnded = false;

// //     void Awake()
// //     {
// //         Instance = this;
// //     }

// //     public bool IsGameEnded()
// //     {
// //         return gameEnded;
// //     }

// //     public void WinGame()
// //     {
// //         if (gameEnded) return;

// //         gameEnded = true;

// //         timer.StopTimer();
// //         board.LockAsWon();

// //         correctPanel.SetActive(true);
// //         wrongPanel.SetActive(false);

// //         Cursor.lockState = CursorLockMode.None;
// //         Cursor.visible = true;
// //     }

// //     public void LoseGame()
// //     {
// //         if (gameEnded) return;

// //         gameEnded = true;

// //         timer.StopTimer();
// //         board.LockAsLost();

// //         zombie.SetActive(true);

// //         correctPanel.SetActive(false);
// //         wrongPanel.SetActive(true);

// //         Cursor.lockState = CursorLockMode.None;
// //         Cursor.visible = true;
// //     }
// // }

// using UnityEngine;

// public class GameManager : MonoBehaviour
// {
//     public static GameManager Instance;

//     [Header("References")]
//     public Timer timer;
//     public BoardClickTrigger board;

//     public GameObject correctPanel;
//     public GameObject wrongPanel;
//     public GameObject zombie;

//     private bool gameEnded = false;

//     void Awake()
//     {
//         Instance = this;
//     }

//     public bool IsGameEnded()
//     {
//         return gameEnded;
//     }

//     public void WinGame()
//     {
//         if (gameEnded) return;

//         gameEnded = true;

//         timer.StopTimer();
//         board.LockAsWon();

//         correctPanel.SetActive(true);
//         wrongPanel.SetActive(false);

//         Cursor.lockState = CursorLockMode.None;
//         Cursor.visible = true;
//     }

//     public void LoseGame()
//     {
//         if (gameEnded) return;

//         gameEnded = true;

//         timer.StopTimer();
//         board.LockAsLost();

//         zombie.SetActive(true);

//         wrongPanel.SetActive(true);

//         Cursor.lockState = CursorLockMode.None;
//         Cursor.visible = true;
//     }
// }

using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("References")]
    public Timer timer;
    public BoardClickTrigger board;

    public GameObject zombie;

    private bool gameEnded = false;

    void Awake()
    {
        Instance = this;
    }

    public bool IsGameEnded()
    {
        return gameEnded;
    }

    public void WinGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        timer.StopTimer();
        board.LockAsWon();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LoseGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        timer.StopTimer();
        board.LockAsLost();

        if (zombie != null)
            zombie.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}