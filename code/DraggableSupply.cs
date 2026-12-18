using UnityEngine;
using UnityEngine.InputSystem;

public class DraggableSupply : MonoBehaviour
{
        public string supplyType;      // "Paper", "Tape", or "Bow"
    public Sprite appliedSprite;   // The sprite shown on the box once applied
    public Color flapColor = Color.white; // Pick the matching color for the paper flaps!

    private Vector3 startPosition;
    private Vector3 dragOffset;
    private Camera cam;
    private SpriteRenderer sr;
    private string defaultSortingLayer;
    private int defaultSortingOrder;

    void Start()
    {
        cam = Camera.main;
        startPosition = transform.position;
        sr = GetComponent<SpriteRenderer>();
        defaultSortingLayer = sr.sortingLayerName;
        defaultSortingOrder = sr.sortingOrder;
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector2 screenPos = Mouse.current.position.ReadValue();
        return cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -cam.transform.position.z));
    }

    void OnMouseDown()
    {
        Vector3 mousePos = GetMouseWorldPos();
        dragOffset = transform.position - new Vector3(mousePos.x, mousePos.y, transform.position.z);

        // Bring the dragged item visually above everything else
        sr.sortingLayerName = "DraggedItem";
        sr.sortingOrder = 20;
    }

    void OnMouseDrag()
    {
        Vector3 mousePos = GetMouseWorldPos();
        transform.position = new Vector3(mousePos.x, mousePos.y, transform.position.z) + dragOffset;
    }

    void OnMouseUp()
    {
        // Restore original sorting layer and order
        sr.sortingLayerName = defaultSortingLayer;
        sr.sortingOrder = defaultSortingOrder;

        // Check all colliders at the drop position (ignoring other Supplies)
        int dropZoneMask = LayerMask.GetMask("DropZones");
        Collider2D[] hits = Physics2D.OverlapPointAll(transform.position, dropZoneMask);

        foreach (Collider2D hit in hits)
        {
            if (supplyType == "Tape" && hit.TryGetComponent(out TapeSpot spot))
            {
                spot.ApplyTape(appliedSprite, transform.position);
                break;
            }
            else if (hit.TryGetComponent(out GiftStation station))
            {
                // Only stop looping if GiftStation actually accepted the item
                if (station.TryApplyItem(this, transform.position))
                {
                    break;
                }
            }
        }

        // Return the supply tool/roll back to its shelf position
        transform.position = startPosition;
    }
}
