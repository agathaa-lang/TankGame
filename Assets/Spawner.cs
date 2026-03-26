using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    void Start()
    {
        InvokeRepeating("SpawnEnemy", 1f, 1.2f);
    }

    void SpawnEnemy()
    {
        int lane = Random.Range(0, 3);

        float xPos = 0f;

        if (lane == 0)
        {
            xPos = -2.5f; // kiri
        }
        else if (lane == 1)
        {
            xPos = 0f; // tengah
        }
        else
        {
            xPos = 2.5f; // kanan
        }

        Vector2 spawnPos = new Vector2(xPos, 6f); // selalu dari atas

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}