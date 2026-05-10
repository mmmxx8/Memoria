using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance;

    [Header("Bars Setup")]
    public RectTransform topBlackBar;
    public RectTransform bottomBlackBar;
    public float transitionSpeed = 1f;

    [Header("Flashback Setup")]
    public GameObject flashbackText;
    public string doctorSceneName = "Operating RoomScene";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // open target scene parallel with transition animation 
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartTransition(string sceneName)
    {
        StartCoroutine(TransitionRoutine(sceneName));
    }

    IEnumerator TransitionRoutine(string sceneName)
    {
        if (flashbackText != null) flashbackText.SetActive(false);

        topBlackBar.sizeDelta = Vector2.zero;
        topBlackBar.anchoredPosition = Vector2.zero;
        bottomBlackBar.sizeDelta = Vector2.zero;
        bottomBlackBar.anchoredPosition = Vector2.zero;

        float elapsed = 0f;
        while (elapsed < transitionSpeed)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / transitionSpeed;

            topBlackBar.anchorMin = new Vector2(0, Mathf.Lerp(1, 0.4f, t));
            bottomBlackBar.anchorMax = new Vector2(1, Mathf.Lerp(0, 0.6f, t));

            yield return null;
        }

        if (sceneName == doctorSceneName && flashbackText != null)
        {
            flashbackText.SetActive(true);    
            yield return new WaitForSeconds(1f);
            flashbackText.SetActive(false);     
        }

        Application.backgroundLoadingPriority = ThreadPriority.High;

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        Application.backgroundLoadingPriority = ThreadPriority.Normal;

        elapsed = 0f;
        while (elapsed < transitionSpeed)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / transitionSpeed;

            topBlackBar.anchorMin = new Vector2(0, Mathf.Lerp(0.4f, 1, t));
            bottomBlackBar.anchorMax = new Vector2(1, Mathf.Lerp(0.6f, 0, t));

            yield return null;
        }
    }
}