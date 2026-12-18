using UnityEngine;
using TMPro;

public class ShipStation : MonoBehaviour
{
    [Header("UI Results Panel")]
    public GameObject resultsPanel;
    public TextMeshProUGUI scoreText;

    void Start()
    {
        if (resultsPanel != null)
            resultsPanel.SetActive(false);
    }

    public void DeliverGift(GameObject finishedGift)
    {
        // 1. Remove the delivered box from the table
        Destroy(finishedGift);

        // 2. Get the full score & tip breakdown BEFORE resetting the order!
        string breakdownText = "<b>ORDER COMPLETE!</b>\nFinal Grade: 100%";
        if (GiftManager.Instance != null)
        {
            breakdownText = GiftManager.Instance.GetScoreBreakdown();
            GiftManager.Instance.ResetOrder();
        }

        // 3. Show the results popup
        if (resultsPanel != null)
        {
            resultsPanel.SetActive(true);
            if (scoreText != null)
            {
                scoreText.text = breakdownText;
            }
        }
    }

    // Wire a "Next Customer" UI button to this method
    public void StartNextCustomer()
    {
        if (GiftManager.Instance != null)
        {
            GiftManager.Instance.SwitchScene("order");
        }
    }
}
