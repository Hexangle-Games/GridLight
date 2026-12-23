using System.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;


/**
* Script for spawning tiles, attached to ground
*/
public class TileSpawner : MonoBehaviour
{

    [SerializeField] private Tile tilePrefab;

    [SerializeField] private Player player;

    public static readonly Tile[,] tiles = new Tile[7, 7];

    private bool running = false;

    private Tile lastDangerTileTouched;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        for (float row = 0, x = -13.5f; row < 7; row++, x += 4.5f)
        {
            for (float col = 0, z = -13.5f; col < tiles.GetLength(1); col++, z += 4.5f)
            {
                tiles[(int) row, (int) col] = spawnTile(x, z);
            }
        }
        spawnNewSafeTiles();
    }

    // Update is called once per frame
    void Update()
    {
        if (!running) generateRedTiles();
        
        Tile closestTile = player.getClosestTileToPlayer();
        if (closestTile.isOnAndDanger() && player.isGrounded())
        {
            if (lastDangerTileTouched != closestTile)
            {
                Lives.loseLife();
                lastDangerTileTouched = closestTile;
            }
        } else
        {
            lastDangerTileTouched = null;
            if (closestTile.isOnAndSafe() && player.isGrounded())
            {
                Score.addScore();
                closestTile.off();
                spawnNewSafeTiles();
            }
        } 
    }

    private void spawnNewSafeTiles()
    {
        bool noSafeTiles = true;
        do
        {
            int tilesSpawned = 0;
            for (int row = 0; row < 7; row++)
            {
                for (int col = 0; col < tiles.GetLength(1); col++)
                {
                    Tile currentTile = tiles[row, col];
                    if (Random.Range(0f, 1f) < 0.02f && currentTile.isOff()) {
                        currentTile.on(false);
                        tilesSpawned++;
                    }
                    if (currentTile.isOnAndSafe()) noSafeTiles = false;
                }
                if (tilesSpawned >= 2) break;
            }
        } while (noSafeTiles);
        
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

    private async Task rowsInSeriesUpDown()
    {
        for (int row = 0; row < tiles.GetLength(0); row++)
        {
            for (int col = 0; col < tiles.GetLength(1); col++)
            {
                if (!tiles[row, col].isOnAndSafe()) tiles[row, col].on(true);
            }
            await Awaitable.WaitForSecondsAsync(0.4f);
            for (int col = 0; col < tiles.GetLength(1); col++)
            {
                if (tiles[row, col].isOnAndDanger()) tiles[row, col].off();
            }
        }
    }

    private async Task rowsInSeriesDownUp()
    {
        for (int row = tiles.GetLength(0) - 1; row >= 0; row--)
        {
            for (int col = 0; col < tiles.GetLength(1); col++)
            {
                if (!tiles[row, col].isOnAndSafe()) tiles[row, col].on(true);
            }
            await Awaitable.WaitForSecondsAsync(0.4f);
            for (int col = 0; col < tiles.GetLength(1); col++)
            {
                if (tiles[row, col].isOnAndDanger()) tiles[row, col].off();
            }
        }
    }

    private async Task rowsInSeriesLeftRight()
    {
        for (int col = 0; col < tiles.GetLength(1); col++)
        {
            for (int row = 0; row < tiles.GetLength(0); row++)
            {
                if (!tiles[row, col].isOnAndSafe()) tiles[row, col].on(true);
            }
            await Awaitable.WaitForSecondsAsync(0.4f);
            for (int row = 0; row < tiles.GetLength(0); row++)
            {
                if (tiles[row, col].isOnAndDanger()) tiles[row, col].off();
            }
        }
    }

    private async Task rowsInSeriesRightLeft()
    {
        for (int col = tiles.GetLength(1) - 1; col >= 0; col--)
        {
            for (int row = 0; row < tiles.GetLength(0); row++)
            {
                if (!tiles[row, col].isOnAndSafe()) tiles[row, col].on(true);
            }
            await Awaitable.WaitForSecondsAsync(0.4f);
            for (int row = 0; row < tiles.GetLength(0); row++)
            {
                if (tiles[row, col].isOnAndDanger()) tiles[row, col].off();
            }
        }
    }

    private async Task snakeRows()
    {
        async Task a()
        {
            for (int row = 0; row < tiles.GetLength(0); row++)
            {
                if (row % 2 == 0)
                {
                    for (int col = 0; col < tiles.GetLength(1); col++)
                    {
                        if (!tiles[row, col].isOnAndSafe())
                        {
                            tiles[row, col].on(true);
                            await Awaitable.WaitForSecondsAsync(0.2f);
                            tiles[row, col].off();
                        }
                    }
                }
                else
                {
                    for (int col = tiles.GetLength(1) - 1; col >= 0; col--)
                    {
                        if (!tiles[row, col].isOnAndSafe())
                        {
                            tiles[row, col].on(true);
                            await Awaitable.WaitForSecondsAsync(0.2f);
                            tiles[row, col].off();
                        }
                    }
                }
            }
        }

        async Task b()
        {
            for (int row = tiles.GetLength(0) - 1; row >= 0; row--)
            {
                if (row % 2 == 0)
                {
                    for (int col = 0; col < tiles.GetLength(1); col++)
                    {
                        if (!tiles[row, col].isOnAndSafe())
                        {
                            tiles[row, col].on(true);
                            await Awaitable.WaitForSecondsAsync(0.2f);
                            tiles[row, col].off();
                        }
                    }
                } else
                {
                    for (int col = tiles.GetLength(1) - 1; col >= 0; col--)
                    {
                        if (!tiles[row, col].isOnAndSafe())
                        {
                            tiles[row, col].on(true);
                            await Awaitable.WaitForSecondsAsync(0.2f);
                            tiles[row, col].off();
                        }
                    }
                }
            }
        }
        
        async Task c()
        {
            for (int col = 0; col < tiles.GetLength(1); col++)
            {
                if (col % 2 == 0)
                {
                    for (int row = 0; row < tiles.GetLength(0); row++)
                    {
                        if (!tiles[row, col].isOnAndSafe())
                        {
                            tiles[row, col].on(true);
                            await Awaitable.WaitForSecondsAsync(0.2f);
                            tiles[row, col].off();
                        }
                    }
                }
                else
                {
                    for (int row = tiles.GetLength(0) - 1; row >= 0; row--)
                    {
                        if (!tiles[row, col].isOnAndSafe())
                        {
                            tiles[row, col].on(true);
                            await Awaitable.WaitForSecondsAsync(0.2f);
                            tiles[row, col].off();
                        }
                    }
                }
            }
        }
    
        async Task d()
        {
            for (int col = tiles.GetLength(1) - 1; col >= 0; col--)
            {
                if (col % 2 == 0)
                {
                    for (int row = 0; row < tiles.GetLength(0); row++)
                    {
                        if (!tiles[row, col].isOnAndSafe())
                        {
                            tiles[row, col].on(true);
                            await Awaitable.WaitForSecondsAsync(0.2f);
                            tiles[row, col].off();
                        }
                    }
                }
                else
                {
                    for (int row = tiles.GetLength(0) - 1; row >= 0; row--)
                    {
                        if (!tiles[row, col].isOnAndSafe())
                        {
                            tiles[row, col].on(true);
                            await Awaitable.WaitForSecondsAsync(0.2f);
                            tiles[row, col].off();
                        }
                    }
                }
            }
        }
    
        await Task.WhenAll(a(), b(), c(), d());
    }

    private async void generateRedTiles()
    {
        running = true;
        int methodToRun = Random.Range(0, 9);
        await Awaitable.WaitForSecondsAsync(1.5f);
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
            case 4:
                await Task.WhenAll(rowsInSeriesUpDown(), rowsInSeriesDownUp());
                break;
            case 5:
                await Task.WhenAll(rowsInSeriesLeftRight(), rowsInSeriesRightLeft());
                break;
            case 6:
                await snakeRows();
                break;
            case 7:
                await Task.WhenAll(rowsInSeriesDownUp(), rowsInSeriesRightLeft());
                break;
            case 8:
                await Task.WhenAll(rowsInSeriesUpDown(), rowsInSeriesLeftRight());
                break;
        }
        running = false;
    }


}
