using UnityEngine;
using Oculus.Haptics;
using System.Collections;

public class ShootBullet : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private int maxBullet = 6;
    [SerializeField] public float shootForce;
    [SerializeField] public Transform shootPoint;
    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private bool infiniteAmmo = false;

    private int currentBulletCount;
    
    private void Start()
    {
        currentBulletCount = maxBullet;
    }

    void Update()
    {
        if (OVRInput.Get(OVRInput.Button.SecondaryHandTrigger))
        {
            ProcessShoot(OVRInput.Button.SecondaryIndexTrigger, OVRInput.Controller.RTouch);
        }
        else if (OVRInput.Get(OVRInput.Button.PrimaryHandTrigger))
        {
            ProcessShoot(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.LTouch);
        }
    }
    private void ProcessShoot(OVRInput.Button triggerButton, OVRInput.Controller controller)
    {
        if (OVRInput.GetDown(triggerButton))
        {   
            if(!infiniteAmmo)
            {
                currentBulletCount--;
                if(currentBulletCount <= 0) return;
            }

            Shoot(controller);
        }
    }

    public void ReloadAmmo()
    {
        currentBulletCount = maxBullet;
    }

    private void Shoot(OVRInput.Controller controller = OVRInput.Controller.RTouch)
    {
        GameObject bulletObj = Instantiate(bullet, shootPoint.position, shootPoint.rotation * Quaternion.Euler(90f, 0f, 0f));
        bulletObj.GetComponent<Rigidbody>().AddForce(shootPoint.forward * shootForce);
        audioSource.Play();
        StartCoroutine(VibrateForSeconds(0.1f, 1, 1, controller)); 
        Destroy(bulletObj, 5f);
    }

    IEnumerator VibrateForSeconds(float duration, float frequency, float amplitude, OVRInput.Controller controller)
    {
        OVRInput.SetControllerVibration(frequency, amplitude, controller);
        yield return new WaitForSeconds(duration);
        OVRInput.SetControllerVibration(0, 0, controller);
    }
}
