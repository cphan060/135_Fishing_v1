using UnityEngine;
using TMPro;
using System.Collections;

public class CatchPopupUI : MonoBehaviour
{
    public GameObject popupPanel;
    public TextMeshProUGUI popupText;

    public void ShowPopup(string message)
    {
        StopAllCoroutines();
        StartCoroutine(ShowPopupRoutine(message));
    }

    IEnumerator ShowPopupRoutine(string message)
    {
        popupPanel.SetActive(true);
        popupText.text = message;

        yield return new WaitForSeconds(3f);

        popupPanel.SetActive(false);
    }
}