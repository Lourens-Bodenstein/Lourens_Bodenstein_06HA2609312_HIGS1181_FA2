using UnityEngine;

public class GridGenerator : MonoBehaviour
{
    [SerializeField] private int width = 12;
    [SerializeField] private int height = 12;
    [SerializeField] private GameObject tilePrefab;

    void Start()
    {
        GenerateGrid();
    }

    void GenerateGrid()
    {
        // Center the grid based on size
        Vector3 offset = new Vector3(-width / 2.0f + 0.5f, -height / 2.0f + 0.5f, 0);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 spawnPos = new Vector3(x, y, 0) + offset;
                GameObject tile = Instantiate(tilePrefab, spawnPos, Quaternion.identity);
                tile.transform.parent = this.transform; // Group tiles
                tile.name = $"Tile_{x}_{y}";
            }
        }
    }
}
