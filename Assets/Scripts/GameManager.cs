using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    private float startDelay = 2;
    private float repeatRate = 2;
    private PlayerController playerControllerScript;
    private float spawnRangeZ = 2.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControllerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        InvokeRepeating("SpawnObstacle", startDelay, repeatRate);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void SpawnObstacle()
    {
        if (playerControllerScript.gameOver == false)
        {
            // Randomly genarate animal index and spawn positions
            // Spawns random type of animal
            int obstacleIndex = Random.Range(0, obstaclePrefabs.Length);
            // Spawns at random Z position from the left
            Vector3 spawnPos = new Vector3(70, 0, Random.Range(-spawnRangeZ, spawnRangeZ));
            Instantiate(obstaclePrefabs[obstacleIndex], spawnPos, obstaclePrefabs[obstacleIndex].transform.rotation);
        }

    }
}
