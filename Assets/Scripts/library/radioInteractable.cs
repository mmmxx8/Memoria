using UnityEngine;
using System.Collections.Generic;
using System.Collections;


public class RadioInteractable : MonoBehaviour
{
    [System.Serializable]
    public class RadioSubtitleData
    {
        public float timestamp; // Time in seconds
        public string text;      // Subtitle text
    }

    [Header("Hint Settings")]
    public string hintBeforePower = "Objective: Find a way to listen to the recording.";
    public string hintAfterPower = "Objective: Follow the instructions from the log.";

    private bool hasBeenOpened = false;

    [Header("Audio & Icons")]
    public AudioSource radioSource;
    public GameObject soundOffIcon;

    [Header("Subtitles")]
    public List<RadioSubtitleData> subtitles;
    private Coroutine subtitleCoroutine;

    private InteractableItem hoverScript;

    void Start()
    {
        hoverScript = GetComponent<InteractableItem>();

        if (radioSource != null)
        {
            // KEEPING YOUR LOGIC: check playOnAwake for icon state
            bool isOn = radioSource.playOnAwake;
            if (soundOffIcon != null) soundOffIcon.SetActive(!isOn);

            // If it plays on awake, start subtitles immediately
            if (isOn) subtitleCoroutine = StartCoroutine(SyncSubtitles());
        }
    }

    public void ToggleRadio()
    {
        if (radioSource == null || hoverScript == null) return;

        if (radioSource.isPlaying)
        {
            radioSource.Stop();
            if (soundOffIcon != null) soundOffIcon.SetActive(true);
            if (subtitleCoroutine != null) StopCoroutine(subtitleCoroutine);
            UIManager.Instance.SetRadioSubtitle("");
        }
        else
        {
            if (!hasBeenOpened)
            {
                hasBeenOpened = true;
            }
            radioSource.Play();
            if (soundOffIcon != null) soundOffIcon.SetActive(false);
            if (subtitleCoroutine != null) StopCoroutine(subtitleCoroutine);
            subtitleCoroutine = StartCoroutine(SyncSubtitles());
        }
    }

    IEnumerator SyncSubtitles()
    {
        while (radioSource.isPlaying)
        {
            float currentTime = radioSource.time;
            string currentLine = "";

            // Loop through subtitles to find the one that should show right now
            foreach (var line in subtitles)
            {
                if (currentTime >= line.timestamp)
                {
                    currentLine = line.text;
                }
            }

            UIManager.Instance.SetRadioSubtitle(currentLine);
            yield return new WaitForSeconds(0.1f);
        }
        UIManager.Instance.SetRadioSubtitle("");
    }
    public string GetCurrentHint()
    {
        return hasBeenOpened ? hintAfterPower : hintBeforePower;
    }
}