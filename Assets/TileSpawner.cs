using System.Collections.Generic;
using UnityEngine;

public class TileSpawner : MonoBehaviour
{

    [SerializeField] private Tile tilePrefab;

    private readonly Tile[][] tiles = new Tile[10][];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int row = 1, x = 5; row <= 10; row++, x += 5)
        {
            for (int col = 1, z = 5; col <= 10; col++, z+=5)
            {
                tiles[row][col] = spawnTile(x, z);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private Tile spawnTile(int x, int z)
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
