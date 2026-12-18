using UnityEngine;

public class GiftStation : MonoBehaviour
{
    public enum WrapState 
    { 
        NeedsGift,      // 1. Box is open; waiting for toy/gift item
        NeedsPackaging, // 2. Toy inside; waiting for stuffing/tissue paper
        NeedsBoxClose,  // 3. Stuffing inside; swipe cardboard flaps shut
        NeedsPaper,     // 4. Box closed; waiting for wrapping paper
        NeedsTape,      // 5. Paper placed; waiting for tape strips
        NeedsBow,       // 6. Taped; waiting for bow
        Complete        // 7. Finished! Ready to ship
    }
    public WrapState currentState = WrapState.NeedsGift;

    [Header("Box & Packing Renderers")]
    public SpriteRenderer openBoxRenderer;
    public SpriteRenderer packedItemRenderer;
    public SpriteRenderer packagingRenderer;
    public SpriteRenderer closedBoxRenderer;

    [Header("Wrapping Renderers")]
    public SpriteRenderer paperBaseRenderer;
    public SpriteRenderer bowRenderer;

    [Header("Interactive Stage Objects")]
    public GameObject[] boxFlaps;      // Cardboard lid flaps (isBoxLidFlap = true)
    public GameObject[] tapeSpots;     // Dotted tape circles

    [Header("Size Settings")]
    public float bowMaxRadius = 1.5f;

    private int boxFlapsClosed = 0;
    private int tapesPlaced = 0;

    void Start()
    {
        if (GiftManager.Instance != null)
        {
            RestoreFromManager();
        }
    }

    private void RestoreFromManager()
    {
        GiftManager gm = GiftManager.Instance;
        currentState = gm.savedState;

        if (currentState == WrapState.NeedsGift)
        {
            openBoxRenderer.enabled = true;
            packedItemRenderer.enabled = false;
            packagingRenderer.enabled = false;
            closedBoxRenderer.enabled = false;
        }
        else if (currentState == WrapState.NeedsPackaging || currentState == WrapState.NeedsBoxClose)
        {
            openBoxRenderer.enabled = true;
            packedItemRenderer.sprite = gm.packedGiftSprite;
            packedItemRenderer.color = gm.packedGiftColor;
            packedItemRenderer.enabled = true;
            closedBoxRenderer.enabled = false;

            if (currentState == WrapState.NeedsBoxClose)
            {
                if (gm.packagingSprite != null)
                {
                    packagingRenderer.sprite = gm.packagingSprite;
                    packagingRenderer.color = gm.packagingColor;
                    packagingRenderer.enabled = true;
                }
                foreach (GameObject flap in boxFlaps) flap.SetActive(true);
            }
            else
            {
                packagingRenderer.enabled = false;
            }
        }
        else
        {
            // Box lid is closed for NeedsPaper and all later stages
            openBoxRenderer.enabled = false;
            packedItemRenderer.enabled = false;
            packagingRenderer.enabled = false;
            foreach (GameObject flap in boxFlaps) flap.SetActive(false);
            closedBoxRenderer.enabled = true;
        }

        // Restore wrapping paper if already applied
        if (currentState >= WrapState.NeedsTape && gm.appliedPaperSprite != null)
        {
            paperBaseRenderer.sprite = gm.appliedPaperSprite;
            paperBaseRenderer.color = Color.white;
            paperBaseRenderer.enabled = true;
        }

        // Restore tape spots
        if (currentState == WrapState.NeedsTape)
        {
            foreach (GameObject spot in tapeSpots) spot.SetActive(true);
        }
        else if (currentState >= WrapState.NeedsBow && gm.appliedTapeSprite != null)
        {
            foreach (GameObject spot in tapeSpots)
            {
                spot.SetActive(true);
                spot.GetComponent<SpriteRenderer>().sprite = gm.appliedTapeSprite;
                spot.GetComponent<Collider2D>().enabled = false;
            }
        }

        // Restore bow
        if (currentState == WrapState.Complete && gm.appliedBowSprite != null)
        {
            bowRenderer.sprite = gm.appliedBowSprite;
            bowRenderer.color = Color.white;
            bowRenderer.transform.localPosition = gm.bowLocalPosition;
            bowRenderer.enabled = true;
        }
    }

    public bool TryApplyItem(DraggableSupply item, Vector2 dropPosition)
    {
        Color itemColor = item.GetComponent<SpriteRenderer>().color;
        GiftManager gm = GiftManager.Instance;

        // STEP 1: Drop Toy/Gift Item inside Open Box
        if (currentState == WrapState.NeedsGift && item.supplyType == "Gift")
        {
            packedItemRenderer.sprite = item.appliedSprite;
            packedItemRenderer.color = itemColor;
            packedItemRenderer.enabled = true;

            currentState = WrapState.NeedsPackaging;

            if (gm != null)
            {
                gm.packedGiftID = item.gameObject.name;
                gm.packedGiftSprite = item.appliedSprite;
                gm.packedGiftColor = itemColor;
                gm.savedState = currentState;
            }
            return true;
        }
        // STEP 2: Drop Stuffing/Packaging over Toy -> Unlocks Cardboard Lid Flaps!
        else if (currentState == WrapState.NeedsPackaging && item.supplyType == "Packaging")
        {
            packagingRenderer.sprite = item.appliedSprite;
            packagingRenderer.color = itemColor;
            packagingRenderer.enabled = true;

            currentState = WrapState.NeedsBoxClose;
            foreach (GameObject flap in boxFlaps) flap.SetActive(true);

            if (gm != null)
            {
                gm.appliedPackagingID = item.gameObject.name;
                gm.packagingSprite = item.appliedSprite;
                gm.packagingColor = itemColor;
                gm.savedState = currentState;
            }
            return true;
        }
        // STEP 4: Drop Wrapping Paper onto Closed Box -> Immediately Unlocks Tape Spots!
        else if (currentState == WrapState.NeedsPaper && item.supplyType == "Paper")
        {
            paperBaseRenderer.sprite = item.appliedSprite;
            paperBaseRenderer.color = Color.white;
            paperBaseRenderer.enabled = true;

            currentState = WrapState.NeedsTape;
            foreach (GameObject spot in tapeSpots) spot.SetActive(true);

            if (gm != null)
            {
                gm.appliedPaperID = item.gameObject.name;
                gm.appliedPaperSprite = item.appliedSprite;
                gm.savedState = currentState;
            }
            return true;
        }
        // STEP 6: Drop Bow onto Taped Box -> Complete!
        else if (currentState == WrapState.NeedsBow && item.supplyType == "Bow")
        {
            bowRenderer.sprite = item.appliedSprite;
            bowRenderer.color = Color.white;
            bowRenderer.transform.position = new Vector3(dropPosition.x, dropPosition.y, -1f);
            bowRenderer.enabled = true;

            float distance = Vector2.Distance(dropPosition, transform.position);
            float bowAccuracy = Mathf.Clamp01(1f - (distance / bowMaxRadius)) * 100f;

            currentState = WrapState.Complete;

            if (gm != null)
            {
                gm.appliedBowID = item.gameObject.name;
                gm.appliedBowSprite = item.appliedSprite;
                gm.bowLocalPosition = bowRenderer.transform.localPosition;
                gm.totalAccuracyScore += bowAccuracy;
                gm.savedState = currentState;
                Debug.Log($"Gift Complete! Final Accuracy: {gm.totalAccuracyScore / (tapeSpots.Length + 1):F0}%");
            }
            return true;
        }

        return false;
    }

    // STEP 3: Called when each cardboard lid flap finishes swinging shut
    public void OnBoxFlapClosed()
    {
        boxFlapsClosed++;
        if (boxFlapsClosed >= boxFlaps.Length)
        {
            openBoxRenderer.enabled = false;
            packedItemRenderer.enabled = false;
            packagingRenderer.enabled = false;
            foreach (GameObject flap in boxFlaps) flap.SetActive(false);

            closedBoxRenderer.enabled = true;
            currentState = WrapState.NeedsPaper;

            if (GiftManager.Instance != null) GiftManager.Instance.savedState = currentState;
        }
    }

    // STEP 5: Called when each tape spot is taped
    public void OnTapePlaced(float accuracy, Sprite tapeSprite)
    {
        tapesPlaced++;
        if (GiftManager.Instance != null)
        {
            GiftManager.Instance.totalAccuracyScore += accuracy;
            GiftManager.Instance.appliedTapeSprite = tapeSprite;
        }

        if (tapesPlaced >= tapeSpots.Length)
        {
            currentState = WrapState.NeedsBow;
            if (GiftManager.Instance != null) GiftManager.Instance.savedState = currentState;
        }
    }
}
