using UnityEngine;
using UnityEngine.InputSystem;

public class DraggableGift : MonoBehaviour
{
    private GiftStation station;
    private Vector3 startPosition;
    private Vector3 dragOffset;
    private Camera cam;
    private bool isDragging = false;

    void Start()
    {
        station = GetComponent<GiftStation>();
        cam = Camera.main;
        startPosition = transform.position;
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector2 screenPos = Mouse.current.position.ReadValue();
        return cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -cam.transform.position.z));
    }

    void OnMouseDown()
    {
        // Only allow dragging the box if the gift is completely wrapped!
        if (station != null && station.currentState == GiftStation.WrapState.Complete)
        {
            isDragging = true;
            Vector3 mousePos = GetMouseWorldPos();
            dragOffset = transform.position - new Vector3(mousePos.x, mousePos.y, transform.position.z);
        }
    }

    void OnMouseDrag()
    {
        if (!isDragging) return;

        Vector3 mousePos = GetMouseWorldPos();
        transform.position = new Vector3(mousePos.x, mousePos.y, transform.position.z) + dragOffset;
    }

    void OnMouseUp()
    {
        if (!isDragging) return;
        isDragging = false;

        // Check if dropped onto the Ship/Delivery Zone
        Collider2D[] hits = Physics2D.OverlapPointAll(transform.position);
        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out ShipStation shipZone))
            {
                shipZone.DeliverGift(gameObject);
                return;
            }
        }

        // Snap back to the counter if dropped outside the delivery zone
        transform.position = startPosition;
    }
}
