using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class LabFlowManager : MonoBehaviour
{
    public static LabFlowManager Instance;

    public static bool isGameOver = false;

    private bool syringePicked = false;
    private bool canPressH = false;

    [Header("End Game Setup")]
    public GameObject finalLoserMenu;
    public GameObject crosshair; 
    public MonoBehaviour playerMovementScript; 

    void Awake()
    {
        Instance = this;
        isGameOver = false; 
    }

    void Start()
    {
        int classFails = PlayerPrefs.GetInt("ClassroomFails", 0);
        int libFails = PlayerPrefs.GetInt("LibraryFails", 0);

        if (classFails >= 2 || libFails >= 2|| ((classFails + libFails) >= 2))
        {
            StartCoroutine(ShowLoserMenuAfterDelay(2f));
            return;
        }

        Invoke("ShowHButtonHint", 30f);
    }

    IEnumerator ShowLoserMenuAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        isGameOver = true;

        if (finalLoserMenu != null) finalLoserMenu.SetActive(true);
        if (crosshair != null) crosshair.SetActive(false);

        if (playerMovementScript != null) playerMovementScript.enabled = false;

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (canPressH && !syringePicked && Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
        {
            UIManager.Instance.ShowMessage("Hint: Look for the syringes on the desk...");
            Invoke("ClearBottomHint", 4f);
        }
    }

    public void PlayerReachedTubes() { }

    void ShowHButtonHint()
    {
        if (!syringePicked)
        {
            UIManager.Instance.ShowTopHint("Press 'H' for Hint");
            canPressH = true;
        }
    }

    void ClearBottomHint()
    {
        UIManager.Instance.ClearMessage();
    }

    public void PlayerPickedSyringe()
    {
        syringePicked = true;
        canPressH = false;
        UIManager.Instance.ClearTopHint();
    }
}