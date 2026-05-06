using UnityEngine;

public class BackToLab : MonoBehaviour
{
    public void LoadLabScene()
    {
        string sceneName = "First Scene";

        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.StartTransition(sceneName);
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }
    }
}