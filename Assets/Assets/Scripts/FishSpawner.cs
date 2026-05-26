using UnityEngine;
using System.Collections;

public class FishSpawner : MonoBehaviour
{
    public GameObject fishPrefab;
    public float[] fishSizes = { 0.5f, 0.75f, 1f, 1.25f, 1.5f };

    public int maxFish = 20;
    public float minSpawnRadius = 12f;
    public float maxSpawnRadius = 16f;
    public float fishYPosition = 2.4f;

    public float minSpawnDelay = 1f;
    public float maxSpawnDelay = 3f;

    public GameObject tinyModel;
    public GameObject smallModel;
    public GameObject mediumModel;
    public GameObject largeModel;
    public GameObject hugeModel;

    void Start()
    {
        StartCoroutine(SpawnFishOverTime());
    }

    IEnumerator SpawnFishOverTime()
    {
        while (true)
        {
            int currentFish = GameObject.FindGameObjectsWithTag("Fish").Length;

            if (currentFish < maxFish)
            {
                SpawnFish();
            }

            float waitTime = Random.Range(minSpawnDelay, maxSpawnDelay);
            yield return new WaitForSeconds(waitTime);
        }
    }

    public float minimumFishSpacing = 4f;

    public void SpawnFish()
    {
        Vector3 spawnPosition = GetValidSpawnPosition();

        GameObject newFish = Instantiate(fishPrefab, spawnPosition, Quaternion.identity);

        Vector3 baseScale = newFish.transform.localScale;

        float randomValue = Random.value;
        float randomSize;

        if (randomValue < 0.50f)
            randomSize = 0.5f;
        else if (randomValue < 0.75f)
            randomSize = 0.75f;
        else if (randomValue < 0.90f)
            randomSize = 1f;
        else if (randomValue < 0.98f)
            randomSize = 1.25f;
        else
            randomSize = 1.5f;

        newFish.transform.localScale = new Vector3(
            baseScale.x * randomSize,
            baseScale.y,
            baseScale.z * randomSize * 1.5f
        );

        FishSwim fishSwim = newFish.GetComponent<FishSwim>();

        if (randomSize == 0.5f)
        {
            fishSwim.fishModelDisplay = tinyModel;
            fishSwim.scoreValue = 5;
            fishSwim.catchMessage = "Tiny fish caught!";
        }
        else if (randomSize == 0.75f)
        {
            fishSwim.fishModelDisplay = smallModel;
            fishSwim.scoreValue = 10;
            fishSwim.catchMessage = "Small fish caught!";
        }
        else if (randomSize == 1f)
        {
            fishSwim.fishModelDisplay = mediumModel;
            fishSwim.scoreValue = 25;
            fishSwim.catchMessage = "Medium fish caught!";
        }
        else if (randomSize == 1.25f)
        {
            fishSwim.fishModelDisplay = largeModel;
            fishSwim.scoreValue = 50;
            fishSwim.catchMessage = "Large fish caught!";
        }
        else
        {
            fishSwim.fishModelDisplay = hugeModel;
            fishSwim.scoreValue = 100;
            fishSwim.catchMessage = "Huge fish caught!";
        }
    }

    Vector3 GetRandomWaterPosition()
    {
        float angle = Random.Range(0f, 360f);
        float distance = Random.Range(minSpawnRadius, maxSpawnRadius);

        float x = Mathf.Cos(angle * Mathf.Deg2Rad) * distance;
        float z = Mathf.Sin(angle * Mathf.Deg2Rad) * distance;

        return new Vector3(x, fishYPosition, z);
    }

    Vector3 GetValidSpawnPosition()
    {
        for (int i = 0; i < 20; i++)
        {
            Vector3 candidate = GetRandomWaterPosition();

            if (IsPositionValid(candidate))
            {
                return candidate;
            }
        }

        // fallback
        return GetRandomWaterPosition();
    }

    bool IsPositionValid(Vector3 position)
    {
        GameObject[] fishList = GameObject.FindGameObjectsWithTag("Fish");

        foreach (GameObject fish in fishList)
        {
            float distance = Vector3.Distance(position, fish.transform.position);

            if (distance < minimumFishSpacing)
            {
                return false;
            }
        }

        return true;
    }
}