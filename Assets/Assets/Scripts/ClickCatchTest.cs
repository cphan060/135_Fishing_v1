using UnityEngine;

public class ClickToCatchFish : MonoBehaviour
{
    void OnMouseDown()
    {
        FishSwim fish = GetComponent<FishSwim>();

        if (fish != null)
        {
            fish.CatchFish();
        }
    }
}