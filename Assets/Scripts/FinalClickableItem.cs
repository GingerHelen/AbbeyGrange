using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class FinalClickableItem : MonoBehaviour
{
    public string itemName;
    public InventoryUI inventoryUI;
    public Sprite inventorySprite;
    public LocationProgressManager progressManager;
    public MessagePopupUI messagePopupUI;

    [SerializeField] private string puzzleSceneName = "Puzzle1";
    [SerializeField] private float delayBeforePuzzle = 2f;

    private bool isTransitioning = false;

    public void TryCollectFinalItem()
    {
        if (isTransitioning) return;

        if (progressManager == null)
        {
            return;
        }

        if (!progressManager.AreAllRegularItemsCollected())
        {
            if (messagePopupUI != null)
            {
                messagePopupUI.ShowMessage("Этот предмет пока нельзя взять. Сначала найдите остальные.");
            }
            return;
        }


        if (inventoryUI != null && inventorySprite != null)
        {
            inventoryUI.AddItem(inventorySprite);
        }

        if (messagePopupUI != null)
        {
            messagePopupUI.ShowMessage("Открывается головоломка...");
        }

        gameObject.SetActive(false);

        StartCoroutine(OpenPuzzleAfterDelay());
    }

    private IEnumerator OpenPuzzleAfterDelay()
    {
        isTransitioning = true;
        yield return new WaitForSeconds(delayBeforePuzzle);
        SceneManager.LoadScene(puzzleSceneName);
    }
}