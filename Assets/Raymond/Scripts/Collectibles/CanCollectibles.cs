
using UnityEngine;

public class CanCollectible : MonoBehaviour
{
    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        PlayerInventory inventory =
            other.GetComponentInParent<PlayerInventory>();

        if (inventory == null)
            return;

        if (inventory.TryCollectCan())
        {
            collected = true;

            Debug.Log("Soda can collected!");

            Destroy(gameObject);
        }
    }
}
