using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    public string mainGameScene = "First Scene";

    [Header("UI Elements")]
    public GameObject continueButton;

    void Start()
    {
        if (continueButton != null)
        {
            if (PlayerPrefs.HasKey("IsFreshGame"))
            {
                continueButton.SetActive(true);
            }
            else
            {
                continueButton.SetActive(false);
            }
        }
    }

    public void StartNewGame()
    {
        PlayerPrefs.DeleteAll();

        PlayerPrefs.SetInt("SurgeryStatus", 0);
        PlayerPrefs.SetInt("ClassroomStatus", 0);
        PlayerPrefs.SetInt("ClassroomFails", 0);
        PlayerPrefs.SetInt("LibraryStatus", 0);
        PlayerPrefs.SetInt("LibraryFails", 0);

        PlayerPrefs.SetInt("IsFreshGame", 1);
        PlayerPrefs.Save();

        TempPlayerMove.hasSavedPosition = false;

        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(mainGameScene);
    }

    public void ContinueGame()
    {
        TempPlayerMove.hasSavedPosition = false; 

        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(mainGameScene);
    }

    public void QuitGameReal()
    {
        Debug.Log("Game is quitting entirely...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}