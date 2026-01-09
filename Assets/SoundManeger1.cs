using UnityEngine;
using UnityEngine.UI;

public class SoundManeger1 : MonoBehaviour
{
    [serializefild]  Slider volumeSlider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!PlayerPrefs.HasKey("musicVolume"))
        {
            PlayerPrefs.SetFloat("musicVolume", 1);
            Load();
        }

        else
        {
            Load();
        }
    }

    public void ChangeVolume()
    {
        AudioLisener.volume = volumeSlider.value;
        Save();
    }
    
    privet void Load()
    {
        volumeSlider.value = PlayePrefs.GetFloat("musicVolume");
    }
    
    privet void Save()
    {
        PlayerPefs.Setfloat("musicVolume", volumeSlider.value);
    }
}