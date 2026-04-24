using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject inventoryItemPrefab;

    public void AddItem(Sprite itemSprite)
    {
        if (itemSprite == null) return;

        GameObject newItem = Instantiate(inventoryItemPrefab, contentParent);

        Image itemImage = newItem.GetComponent<Image>();
        if (itemImage != null)
        {
            itemImage.sprite = itemSprite;
            itemImage.preserveAspect = true;
        }
    }
}