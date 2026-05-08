using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    public string mainGameScene = "First Scene";

    public void StartGame()
    {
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

    public void QuitGameReal()
    {
        Debug.Log("Game is quitting entirely...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}