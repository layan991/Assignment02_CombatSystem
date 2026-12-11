using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public Transform spawnPoint;

    private void Start()
    {
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError(gameObject.name + ": No enemy prefabs assigned.");
            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogError(gameObject.name + ": No spawn point assigned.");
            return;
        }

        int index = Random.Range(0, enemyPrefabs.Length);
        GameObject chosenPrefab = enemyPrefabs[index];

        if (chosenPrefab == null)
        {
            Debug.LogError(gameObject.name + ": Enemy prefab at index " + index + " is empty.");
            return;
        }

        Instantiate(chosenPrefab, spawnPoint.position, Quaternion.identity);
        Debug.Log("Spawned: " + chosenPrefab.name);
    }
}