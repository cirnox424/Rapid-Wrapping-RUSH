using UnityEngine;

public class BoxSizeSelector : MonoBehaviour
{
    public CounterSpawner spawner;
    public int sizeIndex; // 0 = Small, 1 = Medium, 2 = Large

    void OnMouseDown()
    {
        if (spawner != null)
        {
            spawner.SelectAndSpawnBox(sizeIndex);
        }
    }
}
