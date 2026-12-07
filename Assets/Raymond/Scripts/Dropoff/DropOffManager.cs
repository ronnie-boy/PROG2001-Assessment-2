
using UnityEngine;

public class DropOffManager : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        PlayerInventory inventory =
            other.GetComponentInParent<PlayerInventory>();

        if (inventory == null)
            return;

        int deposited = inventory.DepositCans();

        if (deposited > 0)
        {
            Debug.Log("Drop-off successful!");
        }
    }
}
