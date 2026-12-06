using UnityEngine;
using static OVRInput;

public class WeaponAim : MonoBehaviour
{   
    [SerializeField] private Controller controller;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private float maxDistance = 50f;

    private Renderer gunRenderer;

    void Start()
    {
        gunRenderer = GetComponent<Renderer>();
    }

    private void Update()
    {
        if (OVRInput.Get(OVRInput.Touch.One, controller))
        {
            if (Physics.Raycast(shootPoint.position, shootPoint.forward, out RaycastHit hit, maxDistance))
            {
                crosshair.SetActive(true);
                crosshair.transform.position = hit.point;

                // Rotate the crosshair to face the camera
                crosshair.transform.rotation = Quaternion.LookRotation(hit.point - Camera.main.transform.position);
            }
            else
            {
                crosshair.SetActive(false);
            }
        }
        
    }
}