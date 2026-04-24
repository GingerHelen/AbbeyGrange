using UnityEngine;

public class LocationProgressManager : MonoBehaviour
{
    [SerializeField] private int totalRegularItems = 0;
    private int collectedRegularItems = 0;

    public bool AreAllRegularItemsCollected()
    {
        return collectedRegularItems >= totalRegularItems;
    }

    public void RegisterRegularItemCollected()
    {
        collectedRegularItems++;
    }
}