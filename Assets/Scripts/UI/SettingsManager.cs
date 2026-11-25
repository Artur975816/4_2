using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    public Slider musicSlider;
    public Slider sfxSlider;
    public TMP_Dropdown qualityDropdown;
    public TMP_Dropdown languageDropdown;

    private void Start()
    {
        if (musicSlider != null)
        {
            musicSlider.minValue = .0001f;
            musicSlider.maxValue = 1f;
            musicSlider.SetValueWithoutNotify(SaveSystem.MusicVolume);
            musicSlider.onValueChanged.AddListener(SetMusic);
        }
        if (sfxSlider != null)
        {
            sfxSlider.minValue = .0001f;
            sfxSlider.maxValue = 1f;
            sfxSlider.SetValueWithoutNotify(SaveSystem.SfxVolume);
            sfxSlider.onValueChanged.AddListener(SetSfx);
        }
        if (languageDropdown != null)
        {
            languageDropdown.SetValueWithoutNotify(SaveSystem.LanguageIndex);
            languageDropdown.onValueChanged.AddListener(SaveSystem.SetLanguageIndex);
        }
        if (qualityDropdown != null)
        {
            qualityDropdown.SetValueWithoutNotify(SaveSystem.QualityLevel);
            qualityDropdown.onValueChanged.AddListener(SaveSystem.SetQualityLevel);
        }
    }

    private void OnDestroy()
    {
        if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(SetMusic);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(SetSfx);
        if (qualityDropdown != null) qualityDropdown.onValueChanged.RemoveListener(SaveSystem.SetQualityLevel);
        if (languageDropdown != null) languageDropdown.onValueChanged.RemoveListener(SaveSystem.SetLanguageIndex);
    }

    private void SetMusic(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(value);
        else SaveSystem.SetMusicVolume(value);
    }

    private void SetSfx(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetSfxVolume(value);
        else SaveSystem.SetSfxVolume(value);
    }
}
