using System.Threading.Tasks;
using UnityEngine;

public class Level10
{
    
    private async Task snakeRows()
    {
        async Task a()
        {
            for (int row = 0; row < TileSpawner.tiles.GetLength(0); row++)
            {
                if (row % 2 == 0)
                {
                    for (int col = 0; col < TileSpawner.tiles.GetLength(1); col++)
                    {
                        if (!TileSpawner.tiles[row, col].isOnAndSafe())
                        {
                            TileSpawner.tiles[row, col].on(true);
                            await Awaitable.WaitForSecondsAsync(0.2f);
                            TileSpawner.tiles[row, col].off();
                        }
                    }
                }
                else
                {
                    for (int col = TileSpawner.tiles.GetLength(1) - 1; col >= 0; col--)
                    {
                        if (!TileSpawner.tiles[row, col].isOnAndSafe())
                        {
                            TileSpawner.tiles[row, col].on(true);
                            await Awaitable.WaitForSecondsAsync(0.2f);
                            TileSpawner.tiles[row, col].off();
                        }
                    }
                }
            }
        }

        async Task b()
        {
            for (int row = TileSpawner.tiles.GetLength(0) - 1; row >= 0; row--)
            {
                if (row % 2 == 0)
                {
                    for (int col = 0; col < TileSpawner.tiles.GetLength(1); col++)
                    {
                        if (!TileSpawner.tiles[row, col].isOnAndSafe())
                        {
                            TileSpawner.tiles[row, col].on(true);
                            await Awaitable.WaitForSecondsAsync(0.2f);
                            TileSpawner.tiles[row, col].off();
                        }
                    }
                } else
                {
                    for (int col = TileSpawner.tiles.GetLength(1) - 1; col >= 0; col--)
                    {
                        if (!TileSpawner.tiles[row, col].isOnAndSafe())
                        {
                            TileSpawner.tiles[row, col].on(true);
                            await Awaitable.WaitForSecondsAsync(0.2f);
                            TileSpawner.tiles[row, col].off();
                        }
                    }
                }
            }
        }
        
        async Task c()
        {
            for (int col = 0; col < TileSpawner.tiles.GetLength(1); col++)
            {
                if (col % 2 == 0)
                {
                    for (int row = 0; row < TileSpawner.tiles.GetLength(0); row++)
                    {
                        if (!TileSpawner.tiles[row, col].isOnAndSafe())
                        {
                            TileSpawner.tiles[row, col].on(true);
                            await Awaitable.WaitForSecondsAsync(0.2f);
                            TileSpawner.tiles[row, col].off();
                        }
                    }
                }
                else
                {
                    for (int row = TileSpawner.tiles.GetLength(0) - 1; row >= 0; row--)
                    {
                        if (!TileSpawner.tiles[row, col].isOnAndSafe())
                        {
                            TileSpawner.tiles[row, col].on(true);
                            await Awaitable.WaitForSecondsAsync(0.2f);
                            TileSpawner.tiles[row, col].off();
                        }
                    }
                }
            }
        }
    
        async Task d()
        {
            for (int col = TileSpawner.tiles.GetLength(1) - 1; col >= 0; col--)
            {
                if (col % 2 == 0)
                {
                    for (int row = 0; row < TileSpawner.tiles.GetLength(0); row++)
                    {
                        if (!TileSpawner.tiles[row, col].isOnAndSafe())
                        {
                            TileSpawner.tiles[row, col].on(true);
                            await Awaitable.WaitForSecondsAsync(0.2f);
                            TileSpawner.tiles[row, col].off();
                        }
                    }
                }
                else
                {
                    for (int row = TileSpawner.tiles.GetLength(0) - 1; row >= 0; row--)
                    {
                        if (!TileSpawner.tiles[row, col].isOnAndSafe())
                        {
                            TileSpawner.tiles[row, col].on(true);
                            await Awaitable.WaitForSecondsAsync(0.2f);
                            TileSpawner.tiles[row, col].off();
                        }
                    }
                }
            }
        }
    
        await Task.WhenAll(a(), b(), c(), d());
    }

}