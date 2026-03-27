using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WaveManager : MonoBehaviour
{
    [SerializeField]private SpawnManager spawnManager;
    private int currentWave = 0;
    public Wave[] waves;
    float currentDelay;

    void Awake()
    {
        currentWave = 0;
        currentDelay = waves[currentWave].DelayStart;
        StartCoroutine(DelayWave());
    }
    void Update()
    {
        if (currentWave > 4)
        {
            SceneManager.LoadScene("FloatingIsland");
        }
    }

    IEnumerator DelayWave()
    {
        while (currentWave < waves.Length)
        {
            yield return new WaitForSeconds(waves[currentWave].DelayStart);
            spawnManager.ChangeWave(waves[currentWave]);
            yield return new WaitUntil(() => spawnManager.IsCompleted());
            currentWave++;
            currentDelay = waves[currentWave].DelayStart;
            yield return null;
            if (currentWave >= waves.Length)
            {
                yield break;
            }
        }
        
    }
}
