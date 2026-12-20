using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    public GameObject[] animalPrefabs;
    public GameObject gameOverScreen;
    private bool highScoreSaved = false;
    private float spawnInterval = 2f;
    private float spawnTimer = 0f;
    private float difficultyIncreaseRate = 0.02f;
    private float minimumSpawnInterval = 0.5f;
    private PlayerController playerControllerScript;
    private float spawnRangeZ = 2.5f;
    [SerializeField] private TMP_Text timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        int animalIndex = MenuManager.Instance.selectedAnimalIndex;

        if (animalIndex >= 0 && animalIndex < animalPrefabs.Length)
        {
            Instantiate(
                animalPrefabs[animalIndex],
                new Vector3(0, 0, 0),
                animalPrefabs[animalIndex].transform.rotation
            );

        }

    }
    void Start()
    {
        playerControllerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        timer.text = "Time: 0.00 seconds";
    }

    void Update()
    {
        if (!playerControllerScript.gameOver)
        {
            spawnTimer += Time.deltaTime;

            if (spawnTimer >= spawnInterval)
            {
                SpawnObstacle();
                spawnTimer = 0f;

                spawnInterval -= difficultyIncreaseRate;

                spawnInterval = Mathf.Max(spawnInterval, minimumSpawnInterval);
            }
            MenuManager.Instance.Player.time += Time.deltaTime;
            timer.text = "Time: " + MenuManager.Instance.Player.time.ToString("F2") + " seconds";
        }
        else if (!highScoreSaved)
        {
            highScoreSaved = true;

            MenuManager.Instance.AddHighScore();

            gameOverScreen.SetActive(true);

            gameOverScreen.GetComponentInChildren<TMPro.TextMeshProUGUI>().text =
                "Game Over!\nYour time: " +
                MenuManager.Instance.Player.time.ToString("F2") +
                " seconds";

            Time.timeScale = 0f;
        }
    }



    public void GameOver()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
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
