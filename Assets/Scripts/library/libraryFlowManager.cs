using UnityEngine;
using UnityEngine.InputSystem;

public class LibraryFlowManager : MonoBehaviour
{
    public static LibraryFlowManager Instance;

    [Header("References")]
    public RadioInteractable radio; // Drag your Radio here in the Inspector

    private bool canPressH = false;

    void Awake() { Instance = this; }

    void Start()
    {
        Invoke("ShowHButtonHint", 30f);
    }

    void Update()
    {
        // Check if H is pressed
        if (canPressH && Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
        {
            if (radio != null)
            {
                // ASK the radio for the current string (Before or After)
                string currentHint = radio.GetCurrentHint();

                // Show it using the Toggle logic
                UIManager.Instance.ToggleTopHint(currentHint);
            }
        }
    }

    void ShowHButtonHint()
    {
        // We use the Top Hint to tell them they CAN press H
        UIManager.Instance.ShowTopHint("Press 'H' for Hint - two hints available");
        canPressH = true;
    }
}