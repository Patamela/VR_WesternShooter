using UnityEngine;

public class MicroGestures : MonoBehaviour
{   
    [SerializeField] private GameObject panelPause;
    [SerializeField] private GameObject panelInventory;

    [SerializeField] private OVRMicrogestureEventSource leftGestureSource;
    

    void Start()
    {   
        if(leftGestureSource == null) return;
        leftGestureSource.GestureRecognizedEvent.AddListener(OnGestureRecognized);
    }

    private void OnGestureRecognized(OVRHand.MicrogestureType gesture)
    {
        if (gesture == OVRHand.MicrogestureType.SwipeRight)
        {
            if(panelPause.activeInHierarchy) ResumeGame();
            else PauseGame();
        }
        else if(gesture == OVRHand.MicrogestureType.SwipeLeft)
        {
            OpenInventory();
        }
    }

    public void ResumeGame()
    {   
        Time.timeScale = 1f;
        panelPause.SetActive(false);
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        panelPause.SetActive(true);
    }

    public void OpenInventory()
    {
        if(panelInventory.activeInHierarchy) panelInventory.SetActive(false);
        else panelInventory.SetActive(true);
    }

}
