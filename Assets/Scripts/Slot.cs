using UnityEngine;
using UnityEngine.UI;

public class Slot : MonoBehaviour
{
    public Items ItemInSlot;
    private Image slotImage;
    private Color originalColor;

    private void Start()
    {
        slotImage = GetComponentInChildren<Image>();
        originalColor = slotImage.color;
    }

    private void OnTriggerEnter(Collider other)
    {
        var item = other.GetComponentInParent<Items>();
        if (item != null) item.slotUnder = this;
    }
    
    private void OnTriggerExit(Collider other)
    {
        var item = other.GetComponentInParent<Items>();
        if (item != null && item.slotUnder == this) item.slotUnder = null;
    }

    public void InsertItem(Items item)
    {
        item.GetComponent<Rigidbody>().isKinematic = true;
        // Ponemos el objeto Item como hijo del slot.
        item.transform.SetParent(transform, true);
        item.transform.localPosition = new Vector3(-0.2f, -0.1f, 0);
        item.transform.localEulerAngles = item.slotRotation;
        item.currentSlot = this;
        ItemInSlot = item;
        if(item.CompareTag("Health")){
            slotImage.color = Color.green;
        }
        else if(item.CompareTag("Ammo")){
            slotImage.color = Color.blue;
        }
        
    }

    public void RemoveItem()
    {
        ItemInSlot = null;
        slotImage.color = originalColor;
    }
}
