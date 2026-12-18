using UnityEngine;

public class TapeSpot : MonoBehaviour
{
    public GiftStation station;
    private bool isTaped = false;

    public void ApplyTape(Sprite tapeSprite, Vector2 dropPos)
    {
        if (isTaped || station.currentState != GiftStation.WrapState.NeedsTape) return;

        isTaped = true;
        GetComponent<SpriteRenderer>().sprite = tapeSprite;
        GetComponent<Collider2D>().enabled = false;

        // Calculate accuracy (0 to 100%) based on how close tape landed to the target center
        float distance = Vector2.Distance(dropPos, transform.position);
        float accuracy = Mathf.Clamp01(1f - (distance / 1.5f)) * 100f;


        station.OnTapePlaced(accuracy, tapeSprite);
    }
}


