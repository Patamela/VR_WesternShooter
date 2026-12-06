using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    [SerializeField] private Light touchLight;

    bool onLight = false;
    
    void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.One))
        {
            onLight = !onLight;
            touchLight.enabled = onLight;
        }

    }
}
