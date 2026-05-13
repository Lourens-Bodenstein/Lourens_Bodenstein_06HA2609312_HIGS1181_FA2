using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public int enemiesToSpawn = 5;

    [SerializeField] private float cellSize = 1.0f;
    [SerializeField] private int gridWidth = 12;
    [SerializeField] private int gridHeight = 12;

    [Header("UI References")]
    public Text enemyCountText;
    public GameObject winPanel;

    private int currentEnemyCount;

    void Start()
    {
        SpawnEnemies();
    }
    void Update()
    {
        // Find all objects with the tag "Enemy"
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        currentEnemyCount = enemies.Length;

        // Update the UI text
        if (enemyCountText != null)
            enemyCountText.text = "Enemies Left: " + currentEnemyCount;

        // Check for Win Condition
        if (currentEnemyCount <= 0 && enemiesToSpawn > 0)
        {
            WinGame();
        }
    }

    void WinGame()
    {
        if (winPanel != null)
            winPanel.SetActive(true);
    }

    void SpawnEnemies()
    {
        List<Vector3> gridPositions = new List<Vector3>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        Vector3 offset = new Vector3(-gridWidth / 2.0f + 0.5f, -gridHeight / 2.0f + 0.5f, 0);

        // 1. Fill the list with all valid positions
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Vector3 pos = new Vector3(x * cellSize, y * cellSize, 0) + offset;

                // Only add if it's far enough from the player
                if (player == null || Vector2.Distance(pos, player.transform.position) > cellSize * 1.5f)
                {
                    gridPositions.Add(pos);
                }
            }
        }

        // 2. Spawn the requested number of enemies
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            if (gridPositions.Count > 0)
            {
                // Pick a random index
                int randomIndex = Random.Range(0, gridPositions.Count);
                Vector3 spawnPos = gridPositions[randomIndex];

                // Create the enemy
                Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

                // Remove this position from the list so two enemies don't overlap
                gridPositions.RemoveAt(randomIndex);
            }
            else
            {
                Debug.LogWarning("Not enough grid space to spawn all enemies!");
                break;
            }
        }
    }
}