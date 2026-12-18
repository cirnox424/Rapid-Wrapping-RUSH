using UnityEngine;
using TMPro;

public class OrderTicketUI : MonoBehaviour
{
    public TextMeshProUGUI ticketText;

    void Start()
    {
        if (GiftManager.Instance != null && !GiftManager.Instance.hasActiveOrder)
        {
            GiftManager.Instance.GenerateNewOrder();
        }
        RefreshTicket();
    }

    public void TakeNewOrderButton()
    {
        if (GiftManager.Instance != null)
        {
            GiftManager.Instance.GenerateNewOrder();
            RefreshTicket();
        }
    }

    public void RefreshTicket()
    {
        if (GiftManager.Instance == null || ticketText == null) return;

        GiftManager gm = GiftManager.Instance;
        string[] sizeNames = { "small", "medium", "large" };
        string boxLabel = sizeNames[Mathf.Clamp(gm.requestedBoxSize, 0, 2)];

        ticketText.text =
            $"<b>ORDER TICKET</b>\n" +
            $"• Box: {boxLabel}\n" +
            $"• Toy: {gm.requestedToyName}\n" +
            $"• Packing: {gm.requestedPackagingName}\n" +
            $"• Paper: {gm.requestedPaperName}\n" +
            $"• Bow: {gm.requestedBowName}";
    }
}
