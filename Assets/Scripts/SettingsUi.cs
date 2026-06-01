using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsUi : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private TMP_Dropdown languageDropdown;

    private void OnEnable() 
    {
       if (DataSaveSystem.Instance != null && DataSaveSystem.Instance.settings != null)
        {
            var settings = DataSaveSystem.Instance.settings;
            
            if (volumeSlider) volumeSlider.value = settings.MusicVolume;
            if (resolutionDropdown) resolutionDropdown.value = settings.ResolutionIndex;
            if (languageDropdown) languageDropdown.value = settings.LanguageIndex;
        }
    }

    private void Start()
    {
        if (SettingsManager.Instance != null)
        {
        volumeSlider.onValueChanged.AddListener(SettingsManager.Instance.SetVolume);
        resolutionDropdown.onValueChanged.AddListener(SettingsManager.Instance.SetResolution);
        languageDropdown.onValueChanged.AddListener(SettingsManager.Instance.SetLanguage);
        }
    }   
}
