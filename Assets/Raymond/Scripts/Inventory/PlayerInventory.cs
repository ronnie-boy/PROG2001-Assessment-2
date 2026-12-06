
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public int maxCapacity = 5;

    public GameObject completionPanel;

    private int carriedCans = 0;
    private int totalDeposited = 0;

    public int CarriedCans
    {
        get { return carriedCans; }
    }

    public int TotalDeposited
    {
        get { return totalDeposited; }
    }

    public bool TryCollectCan()
    {
        if (carriedCans >= maxCapacity)
        {
            Debug.Log("Inventory full! Deposit your cans first.");
            return false;
        }

        carriedCans++;

        Debug.Log("Can collected! Inventory: " +
                  carriedCans + "/" + maxCapacity);

        return true;
    }

    public int DepositCans()
    {
        if (carriedCans == 0)
        {
            Debug.Log("You have no cans to deposit!");
            return 0;
        }

        int deposited = carriedCans;

        totalDeposited += carriedCans;
        carriedCans = 0;

        Debug.Log("Deposited " + deposited +
                  " cans! Total deposited: " +
                  totalDeposited + "/10");

        if (totalDeposited >= 10)
        {
            completionPanel.SetActive(true);
        }

        return deposited;
    }
}
