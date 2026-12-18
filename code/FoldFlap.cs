using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class FoldFlap : MonoBehaviour
{
    public GiftStation station;
    public Vector2 requiredSwipeDirection = Vector2.right;
    public float swipeDistanceNeeded = 0.25f;
    public float foldDuration = 0.25f;

    [Header("Swing Angle (Z Rotation)")]
    public float closedAngleZ = 0f;

    private Vector2 dragStart;
    private bool isFolded = false;

    private Vector2 GetMouseWorldPos()
    {
        Vector2 screenPos = Mouse.current.position.ReadValue();
        return Camera.main.ScreenToWorldPoint(screenPos);
    }

    void OnMouseDown()
    {
        if (!isFolded)
            dragStart = GetMouseWorldPos();
    }

    void OnMouseDrag()
    {
        if (isFolded) return;

        Vector2 currentPos = GetMouseWorldPos();
        Vector2 swipeVector = currentPos - dragStart;

        float progress = Vector2.Dot(swipeVector, requiredSwipeDirection.normalized);

        if (progress >= swipeDistanceNeeded)
        {
            isFolded = true;
            GetComponent<Collider2D>().enabled = false;
            StartCoroutine(AnimateSwing());
        }
    }

    IEnumerator AnimateSwing()
    {
        Quaternion startRot = transform.localRotation;
        Quaternion endRot = Quaternion.Euler(0f, 0f, closedAngleZ);

        float elapsed = 0f;
        while (elapsed < foldDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / foldDuration);
            transform.localRotation = Quaternion.Slerp(startRot, endRot, t);
            yield return null;
        }

        transform.localRotation = endRot;

        // Subtle crease shadow once closed
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = new Color(sr.color.r * 0.92f, sr.color.g * 0.92f, sr.color.b * 0.92f, sr.color.a);
        }

        station.OnBoxFlapClosed();
    }
}
