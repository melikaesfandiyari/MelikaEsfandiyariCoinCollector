using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public int coinCount = 20;
    public Vector3 spawnArea = new Vector3(20, 0, 20);

    void Start()
    {
        for (int i = 0; i < coinCount; i++)
        {
            Vector3 randomPos = new Vector3(
                Random.Range(-spawnArea.x/2, spawnArea.x/2),
                0.5f,
                Random.Range(-spawnArea.z/2, spawnArea.z/2)
            );
            Instantiate(coinPrefab, randomPos, Quaternion.identity);
        }
    }
}