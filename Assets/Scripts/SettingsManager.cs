using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject settingsPanel;

    [Header("Scripts References")]
    public PauseMenuController pauseMenuScript; 

    [Header("Settings Controls")]
    public Slider volumeSlider;
    public Toggle muteToggle;
    public Toggle fullscreenToggle;

    void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("GameVolume", 1f);
        bool isMuted = PlayerPrefs.GetInt("IsMuted", 0) == 1;
        bool isFullscreen = PlayerPrefs.GetInt("IsFullscreen", 1) == 1;

        if (volumeSlider != null) volumeSlider.value = savedVolume;
        if (muteToggle != null) muteToggle.isOn = isMuted;
        if (fullscreenToggle != null) fullscreenToggle.isOn = isFullscreen;

        ApplyAudioSettings(savedVolume, isMuted);
        Screen.fullScreen = isFullscreen;

        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void SetVolume(float volume)
    {
        PlayerPrefs.SetFloat("GameVolume", volume);
        bool isMuted = muteToggle != null ? muteToggle.isOn : false;
        ApplyAudioSettings(volume, isMuted);
    }

    public void SetMute(bool isMuted)
    {
        PlayerPrefs.SetInt("IsMuted", isMuted ? 1 : 0);
        float currentVolume = volumeSlider != null ? volumeSlider.value : 1f;
        ApplyAudioSettings(currentVolume, isMuted);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        PlayerPrefs.SetInt("IsFullscreen", isFullscreen ? 1 : 0);
        Screen.fullScreen = isFullscreen;
    }

    private void ApplyAudioSettings(float volume, bool isMuted)
    {
        if (isMuted)
        {
            AudioListener.volume = 0f;
        }
        else
        {
            AudioListener.volume = volume;
        }
    }

    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
        if (pauseMenuScript != null && pauseMenuScript.pauseCanvas != null)
        {
            pauseMenuScript.pauseCanvas.SetActive(false);
        }
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        PlayerPrefs.Save();

        if (pauseMenuScript != null && pauseMenuScript.pauseCanvas != null)
        {
            pauseMenuScript.pauseCanvas.SetActive(true);
        }
    }
}