using UnityEngine;

public class CounterSpawner : MonoBehaviour
{
    public GameObject smallBoxPrefab;
    public GameObject mediumBoxPrefab;
    public GameObject largeBoxPrefab;

    private GameObject currentGift;

    void Start()
    {
        // Only spawn a box automatically if the player already picked one!
        if (GiftManager.Instance != null && GiftManager.Instance.hasBoxSpawned)
        {
            SpawnBox(GiftManager.Instance.selectedBoxSize);
        }
    }

        public void SelectAndSpawnBox(int sizeIndex)
    {
        if (GiftManager.Instance != null)
        {
            GiftManager.Instance.selectedBoxSize = sizeIndex;
            GiftManager.Instance.hasBoxSpawned = true;
            GiftManager.Instance.savedState = GiftStation.WrapState.NeedsGift;
            GiftManager.Instance.packedGiftID = "";
            GiftManager.Instance.packedGiftSprite = null;
            GiftManager.Instance.packagingSprite = null;
            GiftManager.Instance.appliedPaperSprite = null;
            GiftManager.Instance.appliedBowSprite = null;
            GiftManager.Instance.totalAccuracyScore = 0f;
        }
        SpawnBox(sizeIndex);
    }


    public void SpawnBox(int sizeIndex)
    {
        if (currentGift != null) Destroy(currentGift);

        GameObject prefab = mediumBoxPrefab;
        if (sizeIndex == 0) prefab = smallBoxPrefab;
        else if (sizeIndex == 2) prefab = largeBoxPrefab;

        currentGift = Instantiate(prefab, transform.position, Quaternion.identity);
    }
}
