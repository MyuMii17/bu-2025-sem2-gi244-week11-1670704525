using System.Collections.Generic;
using NUnit.Framework;
using Unity.Hierarchy;
using UnityEngine;

public class PowerSelfReset : MonoBehaviour
{
   public SpawnManager spawnManager;

    void Start()
    {
        GameObject spawnObj =  GameObject.Find("SpawnManager");
        spawnManager = spawnObj.GetComponent<SpawnManager>();
    }
    void Update()
    {
        if (spawnManager.IsCompleted())
        {
            Destroy(gameObject);
        }
    }
}
