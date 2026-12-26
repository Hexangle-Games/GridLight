using System.Threading.Tasks;
using UnityEngine;

public class Level1 : BaseLevel
{

    override protected void Start()
    {
        base.Start();
        goal = 10;
        timeBetween = 2.0f;
        methods.Add(rowsInSeriesUpDown);
        methods.Add(rowsInSeriesDownUp);
        methods.Add(rowsInSeriesLeftRight);
        methods.Add(rowsInSeriesRightLeft);
    }

    protected async Task rowsInSeriesUpDown()
    {
        for (int row = 0; row < TileSpawner.tiles.GetLength(0); row++)
        {
            for (int col = 0; col < TileSpawner.tiles.GetLength(1); col++)
            {
                if (!TileSpawner.tiles[row, col].isOnAndSafe()) TileSpawner.tiles[row, col].on(true);
            }
            await Awaitable.WaitForSecondsAsync(0.4f);
            for (int col = 0; col < TileSpawner.tiles.GetLength(1); col++)
            {
                if (TileSpawner.tiles[row, col].isOnAndDanger()) TileSpawner.tiles[row, col].off();
            }
        }
    }

    protected async Task rowsInSeriesDownUp()
    {
        for (int row = TileSpawner.tiles.GetLength(0) - 1; row >= 0; row--)
        {
            for (int col = 0; col < TileSpawner.tiles.GetLength(1); col++)
            {
                if (!TileSpawner.tiles[row, col].isOnAndSafe()) TileSpawner.tiles[row, col].on(true);
            }
            await Awaitable.WaitForSecondsAsync(0.4f);
            for (int col = 0; col < TileSpawner.tiles.GetLength(1); col++)
            {
                if (TileSpawner.tiles[row, col].isOnAndDanger()) TileSpawner.tiles[row, col].off();
            }
        }
    }

    protected async Task rowsInSeriesLeftRight()
    {
        for (int col = 0; col < TileSpawner.tiles.GetLength(1); col++)
        {
            for (int row = 0; row < TileSpawner.tiles.GetLength(0); row++)
            {
                if (!TileSpawner.tiles[row, col].isOnAndSafe()) TileSpawner.tiles[row, col].on(true);
            }
            await Awaitable.WaitForSecondsAsync(0.4f);
            for (int row = 0; row < TileSpawner.tiles.GetLength(0); row++)
            {
                if (TileSpawner.tiles[row, col].isOnAndDanger()) TileSpawner.tiles[row, col].off();
            }
        }
    }

    protected async Task rowsInSeriesRightLeft()
    {
        for (int col = TileSpawner.tiles.GetLength(1) - 1; col >= 0; col--)
        {
            for (int row = 0; row < TileSpawner.tiles.GetLength(0); row++)
            {
                if (!TileSpawner.tiles[row, col].isOnAndSafe()) TileSpawner.tiles[row, col].on(true);
            }
            await Awaitable.WaitForSecondsAsync(0.4f);
            for (int row = 0; row < TileSpawner.tiles.GetLength(0); row++)
            {
                if (TileSpawner.tiles[row, col].isOnAndDanger()) TileSpawner.tiles[row, col].off();
            }
        }
    }

    

}