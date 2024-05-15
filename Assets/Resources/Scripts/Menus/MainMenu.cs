using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] SettingsMenu settingsMenu;
    [SerializeField] GameObject quitConfirmationPrompt;
    
    // Start is called before the first frame update
    void Start()
    {
        settingsMenu.LoadVolumeOptions();
        quitConfirmationPrompt.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGame() {
        SceneManager.LoadScene("Intro CS");
    }

    public void QuitQame() {
        Debug.Log("Game Exited");
        Application.Quit();
    }   
}
