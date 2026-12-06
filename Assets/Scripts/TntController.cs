using UnityEngine;

public class TntController : MonoBehaviour
{   
    private bool collected = false;

    void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            if(collected) return;

            InventoryController inventory = collider.gameObject.GetComponent<InventoryController>();

            if(inventory == null) return;

            collected = true;
            inventory.AddTNT();
            gameObject.SetActive(false);
        }
    }
}
