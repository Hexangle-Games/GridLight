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

    private Tile lastDangerTileTouched;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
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


}
