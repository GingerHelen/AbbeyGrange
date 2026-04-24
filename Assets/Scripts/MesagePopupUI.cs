using UnityEngine;
using TMPro;
using System.Collections;

public class MessagePopupUI : MonoBehaviour
{
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private float showDuration = 2f;

    private Coroutine currentCoroutine;

    public void ShowMessage(string text)
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }

        popupPanel.SetActive(true);
        messageText.text = text;

        currentCoroutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(showDuration);
        popupPanel.SetActive(false);
        currentCoroutine = null;
    }
}