using UnityEngine;

public class Buttons : MonoBehaviour
{   
    [SerializeField] private GameObject canvasPanel;

    public void OnStartGameButtonPressed()
    {
        SceneLoader.instance.LoadScene("GameScene");
    }

    public void OnSettingsButtonPressed()
    {   
        if(canvasPanel.activeInHierarchy) canvasPanel.SetActive(false);
        else canvasPanel.SetActive(true);
    }

    public void OnRespawnCansButtonPressed()
    {
        GameController.Instance.RespawnCans();
    }
}
