using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject pauseCanvas;
    public GameObject crosshair;

    [Header("UI To Hide During Pause")]
    public GameObject[] uiElementsToHide;

    [Header("Canvases That Prevent Pause")]
    public GameObject[] puzzleCanvases; 

    [Header("Player Settings")]
    public MonoBehaviour playerMovementScript;

    [Header("Settings Reference")]
    public SettingsManager settingsManager;

    private bool isPaused = false;
    private CursorLockMode previousLockState;
    private bool previousCursorVisibility;

    private bool wasPlayerMovementEnabled;

    void Start()
    {
        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (LabFlowManager.isGameOver)
            {
                QuitToMenu();
                return;
            }
            if (settingsManager != null && settingsManager.settingsPanel.activeInHierarchy)
            {
                settingsManager.CloseSettings();
                return;
            }
            bool isPuzzleOpen = false;
            if (puzzleCanvases != null)
            {
                foreach (GameObject puzzle in puzzleCanvases)
                {
                    if (puzzle != null && puzzle.activeInHierarchy)
                    {
                        isPuzzleOpen = true;
                        break;
                    }
                }
            }

            if (isPuzzleOpen && !isPaused)
            {
                return;
            }

            if (isPaused) Resume();
            else Pause();
        }
    }

    public void Pause()
    {
        isPaused = true;

        previousLockState = Cursor.lockState;
        previousCursorVisibility = Cursor.visible;

        if (playerMovementScript != null)
        {
            wasPlayerMovementEnabled = playerMovementScript.enabled;
            playerMovementScript.enabled = false;
        }

        pauseCanvas.SetActive(true);

        if (crosshair != null) crosshair.SetActive(false);

        foreach (GameObject ui in uiElementsToHide)
        {
            if (ui != null) ui.SetActive(false);
        }

        Time.timeScale = 0f;

        AudioListener.pause = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        isPaused = false;
        pauseCanvas.SetActive(false);

        if (crosshair != null) crosshair.SetActive(true);

        foreach (GameObject ui in uiElementsToHide)
        {
            if (ui != null) ui.SetActive(true);
        }

        Time.timeScale = 1f;

        AudioListener.pause = false;

        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = wasPlayerMovementEnabled;
        }

        Cursor.lockState = previousLockState;
        Cursor.visible = previousCursorVisibility;
    }

    public void QuitToMenu()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        int classFails = PlayerPrefs.GetInt("ClassroomFails", 0);
        int libFails = PlayerPrefs.GetInt("LibraryFails", 0);

        if (currentScene == "First Scene")
        {
            TempPlayerMove playerMove = FindObjectOfType<TempPlayerMove>();
            if (playerMove != null)
            {
                playerMove.SavePlayerState();
            }
            Debug.Log("Quit from Lab. Position saved. No fails added.");
        }
        else if (currentScene == "classroom")
        {
            classFails++;
            PlayerPrefs.SetInt("ClassroomFails", classFails);
            PlayerPrefs.SetInt("ClassroomStatus", -1);
            Debug.Log("Classroom failed. Status set to -1");
        }
        else if (currentScene == "library scene")
        {
            libFails++;
            PlayerPrefs.SetInt("LibraryFails", libFails);
            PlayerPrefs.SetInt("LibraryStatus", -1);
            Debug.Log("Library failed. Status set to -1");
        }

        if ((classFails + libFails) >= 2)
        {
            PlayerPrefs.DeleteKey("IsFreshGame");
            Debug.Log("Game Over! Save deleted. Continue button will hide.");
        }

        PlayerPrefs.Save();

        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene("start game menu");
    }
}