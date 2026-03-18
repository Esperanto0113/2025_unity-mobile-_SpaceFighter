using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    int randomX;
    int randomY;
    float timer = 0.0f;
    float gameTimer = 0.0f;
    float spawnTime = 3.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        gameTimer += Time.deltaTime;

        if(10 < gameTimer && gameTimer <= 20)
        {
            spawnTime = 2.0f;
        }
        else if(20 < gameTimer)
        {
            spawnTime = 1.0f;
        }

        if(timer >= spawnTime)
        {
            SpawnEnemy();
            timer = 0.0f;
        }
    }

    void SpawnEnemy()
    {
        randomX = Random.Range(-20, 20);
        randomY = Random.Range(-10, 10);
        Vector3 spawnPosition = new Vector3(randomX, randomY, 40);
        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }
}
