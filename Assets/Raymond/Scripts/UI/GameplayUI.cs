
using UnityEngine;
using TMPro;

public class GameplayUI : MonoBehaviour
{
    public PlayerInventory playerInventory;

    public TMP_Text carriedCansText;
    public TMP_Text depositedCansText;
    public TMP_Text objectiveText;
    public TMP_Text feedbackText;

    public GameObject completionPanel;

    private bool completionShown = false;

    void Start()
    {
        if (completionPanel != null)
        {
            completionPanel.SetActive(false);
        }

        if (feedbackText != null)
        {
            feedbackText.text = "";
        }
    }

    void Update()
    {
        if (playerInventory == null)
            return;

        carriedCansText.text =
            "Cans Carried: " +
            playerInventory.CarriedCans + "/5";

        depositedCansText.text =
            "Cans Deposited: " +
            playerInventory.TotalDeposited + "/10";

        if (playerInventory.TotalDeposited >= 10 &&
            !completionShown)
        {
            completionShown = true;

            completionPanel.SetActive(true);

            if (objectiveText != null)
            {
                objectiveText.text = "MISSION COMPLETE!";
            }
        }
    }

    public void ShowFeedback(string message)
    {
        if (feedbackText != null)
        {
            feedbackText.text = message;
        }
    }
}
