using System.Collections;
using UnityEngine;

public class BulletManager : MonoBehaviour
{
    public GameController gameController;
    
    void OnCollisionEnter(Collision obj)
    {
        if(GameController.Instance != null) GameController.Instance.TargetHit(obj.gameObject);
    }

}
