using UnityEngine;

public class Items : MonoBehaviour
{
    public Vector3 slotRotation = Vector3.zero;
    [HideInInspector] public Slot currentSlot; // slot que ocupa el objeto
    [HideInInspector] public Slot slotUnder; // slot sobre el que está el objeto
    
    // InteractableUnityEventWrapper > When Select ()
    public void OnGrabbed()
    {   
        // Implementation for when the item is grabbed
        if (currentSlot != null)
        {   
            currentSlot.RemoveItem();
            currentSlot = null;
        }
        transform.SetParent(null, true);
    }   

    // InteractableUnityEventWrapper > When Unselect ()
    public void OnReleased()
    {   
        if (slotUnder != null && slotUnder.ItemInSlot == null)
        {
            slotUnder.InsertItem(this);
        }
    }
}
