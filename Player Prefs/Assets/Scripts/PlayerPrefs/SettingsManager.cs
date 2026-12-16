using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public TMP_Dropdown jumpkeyInput;
    public Slider volumeSlider;
    public TMP_Dropdown graphics;
    public Slider sensSlider;

    void Start()
    {
        jumpkeyInput.value = PlayerPrefs.GetInt("JumpKey", 0);
        volumeSlider.value = PlayerPrefs.GetFloat("Volume", 0.5f);

        graphics.value = PlayerPrefs.GetInt("Graphics", 1);
        sensSlider.value = PlayerPrefs.GetFloat("Sens", 1.0f);
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetInt("JumpKey", jumpkeyInput.value);
        PlayerPrefs.SetFloat("Volume", volumeSlider.value);

        PlayerPrefs.SetInt("Graphics", graphics.value);
        PlayerPrefs.SetFloat("Sens", sensSlider.value);
        PlayerPrefs.Save();
    }

    public void ResetSettings()
    {
        PlayerPrefs.DeleteAll();

        jumpkeyInput.value = 0;
        volumeSlider.value = 0.5f;
        sensSlider.value = 1f;
        graphics.value = 1;
    }
}
