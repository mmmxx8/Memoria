using UnityEngine;

public class RadioInteractable : MonoBehaviour
{
    [Header("Audio & Icons")]
    public AudioSource radioSource;
    public GameObject soundOffIcon;

    private InteractableItem hoverScript;

    void Start()
    {
        hoverScript = GetComponent<InteractableItem>();

        // Set initial state
        if (radioSource != null)
        {
            bool isOn = radioSource.playOnAwake;
            if (soundOffIcon != null) soundOffIcon.SetActive(!isOn);
        }
    }

    // Called by InteractableItem.OnInteract()
    public void ToggleRadio()
    {
        if (radioSource == null || hoverScript == null) return;

        if (radioSource.isPlaying)
        {
            radioSource.Stop();
            if (soundOffIcon != null) soundOffIcon.SetActive(true);
        }
        else
        {
            radioSource.Play();
            if (soundOffIcon != null) soundOffIcon.SetActive(false);
        }
    }
}