
using UnityEngine;
using TMPro;

public class GameplayUI : MonoBehaviour
{
    public PlayerInventory playerInventory;

    public TMP_Text CarriedCans_Text;
    public TMP_Text DepositedCans_Text;
    public TMP_Text Objective_Text;

    public GameObject CompletionPanel;

    private bool completionShown = false;

    void Start()
    {
        if (CompletionPanel != null)
        {
            CompletionPanel.SetActive(false);
        }

        if (Objective_Text != null)
        {
            Objective_Text.text = "Collect and deposit 10 cans!";
        }
    }

    void Update()
    {
        if (playerInventory == null)
            return;

        if (CarriedCans_Text != null)
        {
            CarriedCans_Text.text =
                "Cans Carried: " +
                playerInventory.CarriedCans + "/5";
        }

        if (DepositedCans_Text != null)
        {
            DepositedCans_Text.text =
                "Cans Deposited: " +
                playerInventory.TotalDeposited + "/10";
        }

        if (playerInventory.TotalDeposited >= 10 &&
            !completionShown)
        {
            completionShown = true;

            if (CompletionPanel != null)
            {
                CompletionPanel.SetActive(true);
            }

            if (Objective_Text != null)
            {
                Objective_Text.text = "MISSION COMPLETE!";
            }
        }
    }
}
