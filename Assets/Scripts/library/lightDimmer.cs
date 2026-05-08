using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LightDimmer : MonoBehaviour
{
    [Header("Lights Setup")]
    public List<Light> targetLights = new List<Light>();

    [Header("UI Elements")]
    public GameObject soundIcon;
    public GameObject loseCanvas;
    public GameObject crosshair;

    [Header("Timing")]
    public float delayBeforeAction = 90f;
    public float flickerDuration = 10f;

    [Header("Flicker Speed")]
    public float minFlickerSpeed = 0.05f;
    public float maxFlickerSpeed = 0.3f;

    void Start()
    {
        StartCoroutine(FlickerEverythingRoutine());
    }

    IEnumerator FlickerEverythingRoutine()
    {
        yield return new WaitForSeconds(delayBeforeAction);

        if (soundIcon != null)
        {
            soundIcon.SetActive(false);
        }

        List<float> startIntensities = new List<float>();
        foreach (Light l in targetLights)
        {
            if (l != null) startIntensities.Add(l.intensity);
            else startIntensities.Add(0);
        }

        float startAmbient = RenderSettings.ambientIntensity;
        float elapsedTime = 0;
        bool isLightOn = true;

        while (elapsedTime < flickerDuration)
        {
            float waitTime = Random.Range(minFlickerSpeed, maxFlickerSpeed);
            elapsedTime += waitTime;

            isLightOn = !isLightOn;

            for (int i = 0; i < targetLights.Count; i++)
            {
                if (targetLights[i] != null)
                {
                    targetLights[i].intensity = isLightOn ? startIntensities[i] : 0f;
                }
            }

            RenderSettings.ambientIntensity = isLightOn ? startAmbient : 0f;

            yield return new WaitForSeconds(waitTime);
        }

        foreach (Light l in targetLights)
        {
            if (l != null) l.intensity = 0f;
        }

        RenderSettings.ambientIntensity = 0f;
        RenderSettings.reflectionIntensity = 0f;

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = Color.black;

        ReflectionProbe[] allProbes = FindObjectsOfType<ReflectionProbe>();
        foreach (ReflectionProbe probe in allProbes)
        {
            probe.enabled = false;
        }

        yield return new WaitForSeconds(1f);

        int libFails = PlayerPrefs.GetInt("LibraryFails", 0) + 1;
        PlayerPrefs.SetInt("LibraryFails", libFails);

        PlayerPrefs.SetInt("LibraryStatus", -1);
        PlayerPrefs.Save();

        if (loseCanvas != null)
        {
            loseCanvas.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (crosshair != null)
        {
            crosshair.SetActive(false);
        }
    }
}