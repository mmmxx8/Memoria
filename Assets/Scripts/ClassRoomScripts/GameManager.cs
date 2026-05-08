using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("References")]
    public Timer timer;

    public ClassRoomClue board;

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

        if (board != null)
        {
            board.enabled = false;
        }
        PlayerPrefs.SetInt("ClassroomStatus", 1);
        PlayerPrefs.Save();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LoseGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        timer.StopTimer();

        if (board != null)
        {
            board.enabled = false;
        }

        if (zombie != null)
            zombie.SetActive(true);
        int fails = PlayerPrefs.GetInt("ClassroomFails", 0) + 1;
        PlayerPrefs.SetInt("ClassroomFails", fails);

        PlayerPrefs.SetInt("ClassroomStatus", -1); // -1 = Lose
        PlayerPrefs.Save();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

    }
}