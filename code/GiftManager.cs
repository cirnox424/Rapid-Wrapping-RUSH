using UnityEngine;
using UnityEngine.SceneManagement;

public class GiftManager : MonoBehaviour
{
    private static GiftManager _instance;
    public static GiftManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<GiftManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("GiftManager (Auto)");
                    _instance = go.AddComponent<GiftManager>();
                }
            }
            return _instance;
        }
    }

    [Header("Available Order Options (Uses Your Inspector Lists!)")]
    public string[] availableToyNames = { "Minecraft", "RDR2", "TF2", "kitty", "teddy", "pebble", "crayons", "boat", "astonaut" };
    public string[] availablePackagingNames = { "paper", "bubblewrap", "packing peanuts" };
    public string[] availablePaperNames = { "red", "blue", "gold", "white", "green", "peppermint", "champane", "newyears" };
    public string[] availableBowNames = { "peppermint", "newyears", "white", "red", "green", "gold" };

    [Header("Customer's Requested Order")]
    public bool hasActiveOrder = false;
    public int currentCustomerSpriteIndex = -1; // Remembers which customer sprite is at the counter
    public int requestedBoxSize = 1;       // 0 = Small, 1 = Medium, 2 = Large
    public string requestedToyName = "";
    public string requestedPackagingName = "";
    public string requestedPaperName = "";
    public string requestedBowName = "";

    [Header("Current Player Progress")]
    public bool hasBoxSpawned = false;
    public GiftStation.WrapState savedState = GiftStation.WrapState.NeedsGift;
    public int selectedBoxSize = 1;

    [Header("Player's Applied Choices")]
    public string packedGiftID;
    public Sprite packedGiftSprite;
    public Color packedGiftColor = Color.white;

    public string appliedPackagingID;
    public Sprite packagingSprite;
    public Color packagingColor = Color.white;

    public string appliedPaperID;
    public Sprite appliedPaperSprite;
    public Color appliedPaperColor = Color.white;

    public Sprite appliedTapeSprite;

    public string appliedBowID;
    public Sprite appliedBowSprite;
    public Vector3 bowLocalPosition;

    public float totalAccuracyScore = 0f;

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    public void GenerateNewOrder()
    {
        ResetOrder();
        hasActiveOrder = true;

        requestedBoxSize = Random.Range(0, 3);

        if (availableToyNames.Length > 0)
            requestedToyName = availableToyNames[Random.Range(0, availableToyNames.Length)];

        if (availablePackagingNames.Length > 0)
            requestedPackagingName = availablePackagingNames[Random.Range(0, availablePackagingNames.Length)];

        if (availablePaperNames.Length > 0)
            requestedPaperName = availablePaperNames[Random.Range(0, availablePaperNames.Length)];

        if (availableBowNames.Length > 0)
            requestedBowName = availableBowNames[Random.Range(0, availableBowNames.Length)];
    }

    private bool NamesMatch(string a, string b)
    {
        if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;
        return a.Trim().ToLower() == b.Trim().ToLower();
    }

    public string GetScoreBreakdown()
    {
        int divisor = (selectedBoxSize == 0) ? 2 : 3;
        float rawPrecision = float.IsNaN(totalAccuracyScore) ? 0f : (totalAccuracyScore / divisor);
        // Gives at least 50% precision just for successfully taping and bowing the gift!
        float precisionScore = Mathf.Clamp(Mathf.Max(rawPrecision, 50f), 0f, 100f);

        float matchScore = 0f;
        if (selectedBoxSize == requestedBoxSize) matchScore += 20f;
        if (NamesMatch(packedGiftID, requestedToyName)) matchScore += 20f;
        if (NamesMatch(appliedPackagingID, requestedPackagingName)) matchScore += 20f;
        if (NamesMatch(appliedPaperID, requestedPaperName)) matchScore += 20f;
        if (NamesMatch(appliedBowID, requestedBowName)) matchScore += 20f;

        // Prints exact comparison in Unity Console so you can verify every item!
        Debug.Log($"[GRADE CHECK] Box: {selectedBoxSize} vs {requestedBoxSize} | " +
                  $"Toy: '{packedGiftID}' vs '{requestedToyName}' | " +
                  $"Pack: '{appliedPackagingID}' vs '{requestedPackagingName}' | " +
                  $"Paper: '{appliedPaperID}' vs '{requestedPaperName}' | " +
                  $"Bow: '{appliedBowID}' vs '{requestedBowName}'");

        float finalGrade = (precisionScore * 0.5f) + (matchScore * 0.5f);
        int tipsEarned = Mathf.RoundToInt((finalGrade / 100f) * 15f);

        return $"<b>ORDER COMPLETE!</b>\n" +
               $"Order Match: {matchScore:F0}%\n" +
               $"Precision: {precisionScore:F0}%\n" +
               $"<b>Final Grade: {finalGrade:F0}%</b>\n" +
               $"Tip Earned: ${tipsEarned}";
    }

    public void SwitchScene(string sceneName)
    {
        if (SceneManager.GetActiveScene().name != sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    public void ResetOrder()
    {
        hasActiveOrder = false;
        hasBoxSpawned = false;
        savedState = GiftStation.WrapState.NeedsGift;

        packedGiftID = "";
        packedGiftSprite = null;
        packedGiftColor = Color.white;

        appliedPackagingID = "";
        packagingSprite = null;
        packagingColor = Color.white;

        appliedPaperID = "";
        appliedPaperSprite = null;
        appliedPaperColor = Color.white;

        appliedTapeSprite = null;

        appliedBowID = "";
        appliedBowSprite = null;

        totalAccuracyScore = 0f;
    }
}
