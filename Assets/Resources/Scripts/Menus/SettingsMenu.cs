using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//using UnityEngine.UIElements;

public class SettingsMenu : MonoBehaviour
{
    //public static SettingsMenu instance;
    [SerializeField] GameObject settingsMenu;
    //[SerializeField] GameObject mainMenu;
    public AudioMixer audioMixer;
    static float masterVol;
    Slider masterSlider;
    static float bgVol;
    Slider bgSlider;
    static float sfxVol;
    Slider sfxSlider;

    // Start is called before the first frame update
    void Awake() {
        Slider[] sliders = FindObjectsOfType<Slider>();
        foreach (Slider slider in sliders) {
            Debug.Log(slider.name);
        }
        masterSlider = sliders[2];
        bgSlider = sliders[1];
        sfxSlider = sliders[0];

        settingsMenu.SetActive(false);
    }

    public void SetMasterVolume(float volume) {
        // the string is the renamed parameter of the master audio mixer
        //Debug.Log(volume);
        audioMixer.SetFloat("MasterVolume", volume);
        //masterVol = volume;
        Debug.Log("master: " + volume);
    }
    public void SetBGVolume(float volume) {
        // the string is the renamed parameter of the master audio mixer
        //Debug.Log(volume);
        audioMixer.SetFloat("BGVolume", volume);
        //bgVol = volume;
        Debug.Log("bg: " + volume);
    }
    public void SetSoundEffectVolume(float volume) {
        // the string is the renamed parameter of the master audio mixer
        //Debug.Log(volume);
        audioMixer.SetFloat("SoundEffectVolume", volume);
        //sfxVol = volume;
        Debug.Log("sfx: " + volume);
    }


    public void LoadVolumeOptions() {
        audioMixer.GetFloat("MasterVolume", out masterVol);
        masterSlider.value = masterVol;

        audioMixer.GetFloat("BGVolume", out bgVol);
        bgSlider.value = bgVol;

        audioMixer.GetFloat("SoundEffectVolume", out sfxVol);
        sfxSlider.value = sfxVol;
        //Debug.Log(masterVol + " " + bgVol + " " + sfxVol);
    }
    
    /*
    // Update is called once per frame
    void Update()
    {  
    }
    */
}
