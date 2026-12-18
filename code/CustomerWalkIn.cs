using System.Collections;
using UnityEngine;

public class CustomerWalkIn : MonoBehaviour
{
    [Header("Your Customer Sprites")]
    public Sprite[] customerSprites;

    [Header("Walk Positions")]
    public Vector2 offscreenStart = new Vector2(18f, -3.1f);
    public Vector2 counterSpot = new Vector2(8.93f, -3.1f);

    [Header("Walk Animation Feel")]
    public float walkSpeed = 7f;
    public float bounceHeight = 0.18f;
    public float bounceSpeed = 14f;
    public float tiltAngle = 4f;

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (customerSprites == null || customerSprites.Length == 0) return;

        GiftManager gm = GiftManager.Instance;

        if (gm != null && gm.currentCustomerSpriteIndex >= 0 && gm.currentCustomerSpriteIndex < customerSprites.Length)
        {
            sr.sprite = customerSprites[gm.currentCustomerSpriteIndex];
            transform.position = counterSpot;
        }
        else
        {
            int idx = Random.Range(0, customerSprites.Length);
            sr.sprite = customerSprites[idx];
            if (gm != null) gm.currentCustomerSpriteIndex = idx;

            StartCoroutine(WalkToCounter());
        }
    }

    IEnumerator WalkToCounter()
    {
        float currentX = offscreenStart.x;
        float baseY = counterSpot.y;
        transform.position = new Vector3(currentX, baseY, transform.position.z);
        float t = 0f;

        while (Mathf.Abs(currentX - counterSpot.x) > 0.05f)
        {
            t += Time.deltaTime;
            currentX = Mathf.MoveTowards(currentX, counterSpot.x, walkSpeed * Time.deltaTime);

            float hop = Mathf.Abs(Mathf.Sin(t * bounceSpeed)) * bounceHeight;
            float waddle = Mathf.Sin(t * bounceSpeed) * tiltAngle;

            transform.position = new Vector3(currentX, baseY + hop, transform.position.z);
            transform.rotation = Quaternion.Euler(0f, 0f, waddle);

            yield return null;
        }

        transform.position = new Vector3(counterSpot.x, counterSpot.y, transform.position.z);
        transform.rotation = Quaternion.identity;
    }
}
