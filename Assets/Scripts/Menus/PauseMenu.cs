using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    // static makes this function not changeable by other scripts
    public static bool gamePaused = false;
    public GameObject pauseScreen;
    [SerializeField] SettingsMenu settingsMenu;

    // Start is called before the first frame update
    void Start()
    {
        //settingsMenu.isMainMenu = false;
        pauseScreen.SetActive(false);
        settingsMenu.LoadVolumeOptions();   
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Cancel")) {
        //if(Input.GetKeyDown(KeyCode.KeypadEnter)) {
            Debug.Log("escape key pressed");

            if(gamePaused) {
                ResumeGame();
            }
            else {
                PauseGame();
            }
        }
    }

    public void ResumeGame() {
        pauseScreen.SetActive(false);
        // return time to normal
        Time.timeScale = 1f;
        gamePaused = false;
    }

    void PauseGame() {
        pauseScreen.SetActive(true);
        // freeze time
        Time.timeScale = 0f;
        gamePaused = true;
    }

    public void ReturnToMainMenu() {
        SceneManager.LoadScene("Main Menu");
    }

    public void QuitQame() {
        Debug.Log("Game Exited");
        Application.Quit();
    } 
}
