using System.Collections;
using Oculus.Haptics;
using UnityEngine;

public class ThrowTnt : MonoBehaviour
{
    [SerializeField] private GameObject tntPrefab;
    [SerializeField] private float launchThreshold =1.5f;
    [SerializeField] private float force = 2f;
    [SerializeField] private float latency= 0.5f;
    [SerializeField] private Transform trackingSpace;
    [SerializeField] private InventoryController inventoryController;

    private float lastThrow;
    private bool canThrow = true;

    void Update()
    {
        if (Time.time < (lastThrow + latency))
        {
            Debug.Log(lastThrow + latency);
            return;
        }
        else
        {
            Throw();
        }   
    }

    private void Throw()
    {   
        if(!inventoryController.UseTNT()) return;
        
        Vector3 controllerVelocity = OVRInput.GetLocalControllerVelocity(OVRInput.Controller.RTouch);
        Quaternion controllerRotation= OVRInput.GetLocalControllerRotation(OVRInput.Controller.RTouch);
            
        float velocity = controllerVelocity.magnitude;

        bool isThrowing = Vector3.Dot(controllerVelocity.normalized, controllerRotation * Vector3.forward) > 0;

        if (velocity > launchThreshold && isThrowing && canThrow)
        {
            canThrow = false;
            Vector3 controllerPosition = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch);

            LaunchTnt(controllerPosition, controllerRotation, controllerVelocity);

            lastThrow = Time.time;
            StartCoroutine(ResetThrow());
            StartCoroutine(VibrateForSeconds(0.1f, 1, 1, OVRInput.Controller.RTouch));

        }
    }

    private void LaunchTnt(Vector3 controllerPosition, Quaternion controllerRotation, Vector3 controllerVelocity)
    {   
        // Convertir la posición y rotación locales a coordenadas del mundo.
        Vector3 worldPosition = trackingSpace.TransformPoint(controllerPosition);
        Quaternion worldRotation = trackingSpace.rotation * controllerRotation;

        GameObject tnt = Instantiate(tntPrefab, worldPosition, worldRotation);

        Rigidbody rb = tnt.GetComponent<Rigidbody>();

        Vector3 throwDirection = worldRotation * Vector3.forward;
        rb.AddForce( throwDirection * controllerVelocity.magnitude * force, ForceMode.VelocityChange);

        Destroy(tnt, 3f);
    }

    IEnumerator VibrateForSeconds(float duration, float frequency, float amplitude, OVRInput.Controller controller)
    {
        OVRInput.SetControllerVibration(frequency, amplitude, controller);
        yield return new WaitForSeconds(duration);
        OVRInput.SetControllerVibration(0, 0, controller);
    }

    IEnumerator ResetThrow()
    {
        yield return new WaitForSeconds(latency);

        canThrow = true;
    }
}
