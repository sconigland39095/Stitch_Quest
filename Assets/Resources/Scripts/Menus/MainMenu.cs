using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] SettingsMenu settingsMenu;
    
    // Start is called before the first frame update
    void Start()
    {
        settingsMenu.LoadVolumeOptions();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGame() {
        SceneManager.LoadScene("Sydnee's");
    }

    public void QuitQame() {
        Debug.Log("Game Exited");
        Application.Quit();
    }   
}
