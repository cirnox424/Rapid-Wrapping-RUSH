using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableOrderTicket : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Top Rail Bar Settings")]
    public RectTransform railBar;       // Assign your top white bar UI Image here!
    public float fixedRailY = -120f;    // Y position hanging down from the top bar
    public float edgePadding = 60f;     // Keeps the ticket from hanging off the ends of the bar

    private RectTransform ticketRect;
    private Canvas parentCanvas;
    private float dragOffsetX;

    void Awake()
    {
        ticketRect = GetComponent<RectTransform>();
        parentCanvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // Bring the ticket visually in front of other UI elements while dragging
        ticketRect.SetAsLastSibling();

        // Calculate horizontal offset so the ticket doesn't jump to the cursor center
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            ticketRect.parent as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localMousePos
        );

        dragOffsetX = ticketRect.anchoredPosition.x - localMousePos.x;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (ticketRect.parent == null) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            ticketRect.parent as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localMousePos
        );

        float targetX = localMousePos.x + dragOffsetX;
        targetX = ClampToRail(targetX);

        // Slide horizontally while locking Y cleanly onto the top rail!
        ticketRect.anchoredPosition = new Vector2(targetX, fixedRailY);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Snap cleanly to the rail bounds on release
        float snappedX = ClampToRail(ticketRect.anchoredPosition.x);
        ticketRect.anchoredPosition = new Vector2(snappedX, fixedRailY);
    }

    private float ClampToRail(float rawX)
    {
        if (railBar != null)
        {
            float halfBarWidth = railBar.rect.width * 0.5f;
            float minX = railBar.anchoredPosition.x - halfBarWidth + edgePadding;
            float maxX = railBar.anchoredPosition.x + halfBarWidth - edgePadding;
            return Mathf.Clamp(rawX, minX, maxX);
        }

        // Fallback if no railBar is assigned: clamp to parent Canvas width
        RectTransform parentRect = ticketRect.parent as RectTransform;
        float fallbackHalfWidth = (parentRect.rect.width * 0.5f) - edgePadding;
        return Mathf.Clamp(rawX, -fallbackHalfWidth, fallbackHalfWidth);
    }
}
