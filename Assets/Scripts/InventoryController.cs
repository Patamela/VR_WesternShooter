using UnityEngine;

public class InventoryController : MonoBehaviour
{
    [SerializeField] private int tntCount = 0;

    public int TNTCount => tntCount;

    public void AddTNT()
    {
        tntCount++;
    }

    public bool UseTNT()
    {
        if (tntCount <= 0)
            return false;

        tntCount--;
        return true;
    }
}
