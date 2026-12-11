using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] prefabList;
    public Transform spawnPoint;
    public float minX;
    public float maxX;
    public float spawnInterval;
    public void Start()
    {
        InvokeRepeating(nameof(SpawnRandomObject), 1f, spawnInterval);
    }

    public void SpawnRandomObject()
    {
        int randomIndex = Random.Range(0, prefabList.Length);
        GameObject randomPrefab = prefabList[randomIndex];
        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPosition = new Vector3(randomX,spawnPoint.position.y, spawnPoint.position.z);
        Instantiate(randomPrefab, spawnPosition, Quaternion.identity);
    }
}
