using UnityEngine;

public class TileSpawner : MonoBehaviour
{

    [SerializeField] private Tile tilePrefab;

    private readonly Tile[,] tiles = new Tile[7, 7];

    private bool running = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (float row = 0, x = -13.5f; row < 7; row++, x += 4.5f)
        {
            for (float col = 0, z = -13.5f; col < 7; col++, z += 4.5f)
            {
                tiles[(int) row, (int) col] = spawnTile(x, z);
                if (Random.Range(0f, 1f) < 0.1f)  tiles[(int) row, (int) col].on(false);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!running) generateRedTiles();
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

    private async Awaitable rowsInSeriesUpDown()
    {
        for (int row = 0; row < 8; row++)
        {
            int prevRow = row - 1;
            for (int col = 0; col < 7; col++)
            {
                if (row >= 0 && row < tiles.GetLength(0) && !tiles[row, col].isOnAndSafe()) tiles[row, col].on(true);
                if (prevRow >= 0 && prevRow < tiles.GetLength(0) && !tiles[prevRow, col].isOnAndSafe()) tiles[prevRow, col].off();
            }
            await Awaitable.WaitForSecondsAsync(0.4f);
        }
    }

    private async Awaitable rowsInSeriesDownUp()
    {
        for (int row = 7; row >= -1; row--)
        {
            int prevRow = row + 1;
            for (int col = 0; col < 7; col++)
            {
                if (row >= 0 && row < tiles.GetLength(0) && !tiles[row, col].isOnAndSafe()) tiles[row, col].on(true);
                if (prevRow >= 0 && prevRow < tiles.GetLength(0) && !tiles[prevRow, col].isOnAndSafe()) tiles[prevRow, col].off();
            }
            await Awaitable.WaitForSecondsAsync(0.4f);
        }
    }

    private async Awaitable rowsInSeriesLeftRight()
    {
        for (int col = 0; col < 8; col++)
        {
            int prevCol = col - 1;
            for (int row = 0; row < 7; row++)
            {
                if (col >= 0 && col < tiles.GetLength(1) && !tiles[row, col].isOnAndSafe()) tiles[row, col].on(true);
                if (prevCol >= 0 && prevCol < tiles.GetLength(1) && !tiles[row, prevCol].isOnAndSafe()) tiles[row, prevCol].off();
            }
            await Awaitable.WaitForSecondsAsync(0.4f);
        }
    }

    private async Awaitable rowsInSeriesRightLeft()
    {
        for (int col = 7; col >= -1; col--)
        {
            int prevCol = col + 1;
            for (int row = 0; row < 7; row++)
            {
                if (col >= 0 && col < tiles.GetLength(0) && !tiles[row, col].isOnAndSafe()) tiles[row, col].on(true);
                if (prevCol >= 0 && prevCol < tiles.GetLength(0) && !tiles[row, prevCol].isOnAndSafe()) tiles[row, prevCol].off();
            }
            await Awaitable.WaitForSecondsAsync(0.4f);
        }
    }

    private async void generateRedTiles()
    {
        int methodToRun = Random.Range(0, 4);
        running = true;
        switch (methodToRun)
        {
            case 0:
                await rowsInSeriesUpDown();
                break;
            case 1:
                await rowsInSeriesDownUp();
                break;
            case 2:
                await rowsInSeriesLeftRight();
                break;
            case 3:
                await rowsInSeriesRightLeft();
                break;
        }
        running = false;
    }


}
