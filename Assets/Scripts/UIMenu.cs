using System;
using UnityEngine;

public class UIMenu : MonoBehaviour
{
    [SerializeField] private GameObject panelSettings;

    void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.Three))
        {
            if(gameObject.activeInHierarchy) ResumeGame();
            else PauseGame();
        }
    }

    /// <summary>
    /// Resumes the game by setting the time scale back to normal and hiding the pause menu.
    /// </summary>
    public void ResumeGame()
    {
        Time.timeScale = 1f;
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Pauses the game by setting the time scale to zero and displaying the pause menu.
    /// </summary>
    public void PauseGame()
    {
        Time.timeScale = 0f;
        gameObject.SetActive(true);
    }

    /// <summary>
    /// Exits the game application. This method is called when the exit button is pressed in the pause menu.    
    /// </summary>
    public void ExitGame()
    {
        Application.Quit();
    }

    /// <summary>
    /// Opens the settings panel from the pause menu and hides the pause menu.
    /// </summary>
    public void OpenPanelSettings()
    {
        gameObject.SetActive(false);
        panelSettings.SetActive(true);
    }

    /// <summary>
    /// Closes the settings panel and returns to the pause menu.
    /// </summary>
    public void ClosePanelSettings()
    {
        panelSettings.SetActive(false);
        gameObject.SetActive(true);
    }


}
