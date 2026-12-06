using System.Collections;
using UnityEngine;

public class BulletManager : MonoBehaviour
{
    public GameController gameController;
    
    void OnCollisionEnter(Collision obj)
    {
        Debug.Log("Derribado");
        Debug.Log("BulletControlller, GameController: "+gameController+" ???");
        
        if(GameController.Instance != null) GameController.Instance.TargetHit(obj.gameObject);
        if(obj.gameObject.CompareTag("Enemy"))
        {
            obj.gameObject.GetComponent<Enemy>().TakeDamage(1);
        }

    }

}
