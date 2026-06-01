using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsManager : MonoBehaviour
{
     public static SettingsManager Instance { get; private set; }

    private SavedData settings;

    private Vector2Int[] resolutions =
    {
        new Vector2Int(1280, 720),
        new Vector2Int(1600, 900),
        new Vector2Int(1920, 1080)
    };

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {

    if (DataSaveSystem.Instance != null)
    {
        settings = DataSaveSystem.Instance.settings;
        if (settings != null)
        {
            ApplySettings();
        }
    }
    }

    public void ApplySettings()
    {
        ApplyVolume();
        ApplyResolution();
        ApplyLanguage();
    }


    public void SetVolume(float volume)
    {
        settings.MusicVolume = volume;

        AudioListener.volume = volume;

        DataSaveSystem.Instance.Save();
    }

    private void ApplyVolume()
    {
        AudioListener.volume = settings.MusicVolume;
    }


    public void SetResolution(int index)
    {
        settings.ResolutionIndex = index;

        ApplyResolution();

        DataSaveSystem.Instance.Save();
    }

    private void ApplyResolution()
    {
        int index = settings.ResolutionIndex;

        Vector2Int resolution = resolutions[index];

        Screen.SetResolution
        (
            resolution.x,
            resolution.y,
            FullScreenMode.FullScreenWindow
        );
    }

    public void SetLanguage(int index)
    {
        settings.LanguageIndex = index;

        ApplyLanguage();

        DataSaveSystem.Instance.Save();
    }

    private void ApplyLanguage()
    {
        switch (settings.LanguageIndex)
        {
            case 0:
                Debug.Log("English");
                break;

            case 1:
                Debug.Log("Ukrainian");
                break;
        }
    }
}
