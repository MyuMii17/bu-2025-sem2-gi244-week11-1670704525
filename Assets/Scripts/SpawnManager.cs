using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject enemyPrefab;

    void Start()
    {
        // InvokeRepeating(nameof(RandomSpawn), 0, 5);
        StartCoroutine(RandomSpawnEnemy());
    }
    void RandomSpawn()
    {
        var index = Random.Range(0, spawnPoints.Length);
        var spawnPoint = spawnPoints[index];
        Instantiate(enemyPrefab,spawnPoint.position, Quaternion.identity);
    }
    IEnumerator RandomSpawnEnemy()
    {
        while(true)
        { 
            RandomSpawn();
            yield return new WaitForSeconds(3);
        }
    }

}
