using UnityEngine;
using System.Collections;

public class FishSwim : MonoBehaviour
{
    public float lifetime = 10f;

    public GameObject fishModelDisplay;
    public float displayTime = 3f;

    public float wiggleSpeed = 4f;
    public float wiggleAmount = 15f;

    private Quaternion startRotation;
    private bool caught = false;

    public int scoreValue = 10;
    public string catchMessage = "Fish Caught!";


    void Start()
    {
        startRotation = transform.rotation;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        if (!caught)
        {
            Wiggle();
        }
    }

    void Wiggle()
    {
        float angle = Mathf.Sin(Time.time * wiggleSpeed) * wiggleAmount;

        transform.rotation =
            startRotation *
            Quaternion.Euler(0f, angle, 0f);
    }

    public void CatchFish()
    {
        CatchPopupUI popupUI = FindObjectOfType<CatchPopupUI>();
        if (caught) return;

        caught = true;

        if (popupUI != null)
        {
            popupUI.ShowPopup(catchMessage);
        }

        FindObjectOfType<PlayerScore>().AddScore(scoreValue);
        StartCoroutine(ShowCaughtFish());
    }

    IEnumerator ShowCaughtFish()
    {
        if (fishModelDisplay != null)
            fishModelDisplay.SetActive(true);

        yield return new WaitForSeconds(displayTime);

        if (fishModelDisplay != null)
            fishModelDisplay.SetActive(false);

        Destroy(gameObject);
    }

    void OnMouseDown()
    {
        CatchFish();
    }
}