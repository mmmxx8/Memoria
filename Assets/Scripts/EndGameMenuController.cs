using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameMenuController : MonoBehaviour
{
    public string mainGameScene = "First Scene";
    public string startMenuScene = "start game menu";

    public void RestartGame()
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

    public void GoToStartMenu()
    {
        PlayerPrefs.DeleteKey("IsFreshGame");
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        AudioListener.pause = false;

        TempPlayerMove.hasSavedPosition = false;

        SceneManager.LoadScene(startMenuScene);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }
}