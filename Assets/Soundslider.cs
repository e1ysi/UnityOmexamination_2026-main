using UnityEngine;
using unityEnigen.UI;
public class Soundslider : MonoBehaviour
{
    [serializeFilde] Slider VolumeSlider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!playerPrefs.HasKey("musicVolume"))
        {
            playerPrefs.SetFolat("musicVolume", 1);
            Load()
        }

        else
        {
            Load()
        }
    }

    public void ChangeVolume()
    {
        AudioListener.volume = volmueSlider.value;
        save()
    }
    
    priver void load()
    {
        volmeSlider.value = PlayerPrefs.GetFloat("musicVolume");
    }
    
    privet void save()
    {
        PlayerPrefs.SetFloat("musicVolume", volumeSlider.value);
    }
    