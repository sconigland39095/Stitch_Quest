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
    public GameObject settingsScreen;
    bool isSettingsUp = false;
    public GameObject controlsScreen;
    bool isControlsUp = false;
    public GameObject confirmMainMenuScreen;
    //public GameObject confirmQuitScreen;
    bool isConfirmUp = false;
    bool canTogglePauseScreen;

    // Start is called before the first frame update
    void Start()
    {
        pauseScreen.SetActive(false);
        controlsScreen.SetActive(false);
        //settingsScreen.SetActive(false);
        confirmMainMenuScreen.SetActive(false);
        //confirmQuitScreen.SetActive(false);

        canTogglePauseScreen = true;
        settingsMenu.LoadVolumeOptions();
        // to unpause the game, if reloading scene
        ResumeGame();   
    }

    // Update is called once per frame
    void Update()
    {
        if (canTogglePauseScreen) {
            if (Input.GetButtonDown("Cancel")) {
                Debug.Log("escape key pressed");

                if(gamePaused) {
                    ResumeGame();
                }
                else {
                    PauseGame();
                }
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

    public void ToggleOptions() {
        // if the screen is up, want to turn off and allow toggle pause menu
        if (isSettingsUp) {
            canTogglePauseScreen = true;
            settingsScreen.SetActive(false);
            isSettingsUp = false;

            // bring back pause menu
            pauseScreen.SetActive(true);
        }
        else {
            canTogglePauseScreen = false;
            settingsScreen.SetActive(true);
            isSettingsUp = true;

            // retract pause menu
            pauseScreen.SetActive(false);
        }
        Debug.Log(canTogglePauseScreen);
    }

    public void ToggleControls() {
        // if the screen is up, want to turn off and allow toggle pause menu
        if (isControlsUp) {
            canTogglePauseScreen = true;
            controlsScreen.SetActive(false);
            isControlsUp = false;

            // bring back pause menu
            pauseScreen.SetActive(true);
        }
        else {
            canTogglePauseScreen = false;
            controlsScreen.SetActive(true);
            isControlsUp = true;

            // retract pause menu
            pauseScreen.SetActive(false);
        }
        Debug.Log(canTogglePauseScreen);
    }

    public void ToggleConfirmMainMenu() {
        if (isConfirmUp) {
            canTogglePauseScreen = true;
            confirmMainMenuScreen.SetActive(false);
            isConfirmUp = false;
        }
        else {
            canTogglePauseScreen = false;
            confirmMainMenuScreen.SetActive(true);
            isConfirmUp = true;
        }
    }

    /*
    public void ToggleConfirmQuit() {
        if (isConfirmUp) {
            canTogglePauseScreen = true;
            confirmQuitScreen.SetActive(false);
            isConfirmUp = false;
        }
        else {
            canTogglePauseScreen = false;
            confirmQuitScreen.SetActive(true);
            isConfirmUp = true;
        }
    }
    */

    public void ReturnToMainMenu() {
        //confirmMainMenuScreen.SetActive(false);
        SceneManager.LoadScene("Main Menu");
    }

    public void QuitQame() {
        //confirmQuitScreen.SetActive(false);
        Debug.Log("Game Exited");
        Application.Quit();
    }
}
