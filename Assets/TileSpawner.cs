using System.Collections.Generic;
using UnityEngine;

public class TileSpawner : MonoBehaviour
{

    [SerializeField] private Tile tilePrefab;

    private readonly Tile[,] tiles = new Tile[7, 7];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (float row = 0, x = -13.5f; row < 7; row++, x += 4.5f)
        {
            for (float col = 0, z = -13.5f; col < 7; col++, z += 4.5f)
            {
                tiles[(int) row, (int) col] = spawnTile(x, z);
                if (Random.Range(0f, 1f) < 0.5f)  tiles[(int) row, (int) col].on(false);
                else if (Random.Range(0f, 1f) < 0.5f) tiles[(int) row, (int) col].on(true);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private Tile spawnTile(float x, float z)
    {
        Tile tile = Instantiate(
            tilePrefab,
            Tile.pos(x, z),
            Quaternion.identity
        );
        tile.off();
        return tile;
    }


}
