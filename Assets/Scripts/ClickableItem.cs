using UnityEngine;
using TMPro;

public class ClickableItem : MonoBehaviour
{
    public string itemName;
    public TextMeshProUGUI targetText;
    public InventoryUI inventoryUI;
    public Sprite inventorySprite;
    public LocationProgressManager progressManager;

    public void CollectItem()
    {
        if (targetText != null)
        {
            targetText.fontStyle |= FontStyles.Strikethrough;
            targetText.color = Color.gray;
        }

        if (inventoryUI != null && inventorySprite != null)
        {
            inventoryUI.AddItem(inventorySprite);
        }

        if (progressManager != null)
        {
            progressManager.RegisterRegularItemCollected();
        }

        gameObject.SetActive(false);
    }
}