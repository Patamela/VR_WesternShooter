using UnityEngine;

public class Buttons : MonoBehaviour
{   
    [SerializeField] private GameObject canvasPanel;

    public void OnExit()
    {
        Application.Quit();
    }

    public void OnToggleCanvasPanel()
    {   
        if(canvasPanel.activeInHierarchy) ResumeGame();
        else PauseGame();
    }

    private void ResumeGame()
    {
        Time.timeScale = 1f;
        canvasPanel.SetActive(false);
    }

    private void PauseGame()
    {
        Time.timeScale = 0f;
        canvasPanel.SetActive(true);
    }

    public void OnRespawnCansButtonPressed()
    {
        GameController.Instance.RespawnCans();
    }
}
