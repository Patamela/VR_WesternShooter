using UnityEngine;

public class AmmoController : MonoBehaviour
{
    private ShootBullet shootBullet;

    private bool collected = false;

    void Awake()
    {
        shootBullet = FindAnyObjectByType<ShootBullet>();
    }

    void OnTriggerEnter(Collider collider)
    {
        if(collider.gameObject.CompareTag("Gun"))
        {
            shootBullet.ReloadAmmo();
            Destroy(gameObject);
        }
    }
}
