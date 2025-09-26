using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenu;
    public GameObject selectCharacterAndStageMenu;
    public GameObject optionMenu;
    public GameObject controlsMenu;
    public GameObject settingsMenu;

    [Header("Exit Confirmation Dialog")]
    public GameObject exitDialog; // ✅ assign in Inspector

    void Start()
    {
        mainMenu.SetActive(true);
        selectCharacterAndStageMenu.SetActive(false);
        optionMenu.SetActive(false);
        controlsMenu.SetActive(false);
        if (settingsMenu != null) settingsMenu.SetActive(false);
        if (exitDialog != null) exitDialog.SetActive(false); // hide initially


    }

    public void PlayButtonClicked()
    {
        mainMenu.SetActive(false);
        selectCharacterAndStageMenu.SetActive(true);
    }

    public void OptionsButtonClicked()
    {
        mainMenu.SetActive(false);
        optionMenu.SetActive(true);
    }

    public void SettingsButtonClicked()
    {
        mainMenu.SetActive(false);
        if (settingsMenu != null) settingsMenu.SetActive(true);
    }

    public void ControlsButtonClicked()
    {
        optionMenu.SetActive(false);
        controlsMenu.SetActive(true);
    }

    public void ExitButtonClicked()
    {


        mainMenu.SetActive(false); 
        if (exitDialog != null)
        {
            exitDialog.SetActive(true); // ✅ show dialog
        }
    }

    public void ConfirmExitYes()
    {
#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }


    public void ConfirmExitNo()
    {
        if (exitDialog != null)
        {
            exitDialog.SetActive(false); // ✅ close dialog
        }

        mainMenu.SetActive(true);
    }

    public void BackButtonClicked()
    {
        mainMenu.SetActive(true);
        selectCharacterAndStageMenu.SetActive(false);
        optionMenu.SetActive(false);
        controlsMenu.SetActive(false);
        if (settingsMenu != null) settingsMenu.SetActive(false);
        if (exitDialog != null) exitDialog.SetActive(false);
    }

    public void SelectCharacterClicked(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void SelectStageClicked(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
