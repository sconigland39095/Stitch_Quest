using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SettingsMenu : MonoBehaviour
{
    public AudioMixer audioMixer;
    public void SetMasterVolume(float volume) {
        // the string is the renamed parameter of the master audio mixer
        //Debug.Log(volume);
        audioMixer.SetFloat("MasterVolume", volume);
    }
    public void SetBGVolume(float volume) {
        // the string is the renamed parameter of the master audio mixer
        //Debug.Log(volume);
        audioMixer.SetFloat("BGVolume", volume);
    }
    public void SetSoundEffectVolume(float volume) {
        // the string is the renamed parameter of the master audio mixer
        //Debug.Log(volume);
        audioMixer.SetFloat("SoundEffectVolume", volume);
    }
    /*
    // Start is called before the first frame update
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    */
}
