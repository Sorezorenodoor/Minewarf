using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public int width = 8; // x: 0 ~ 7
    public int height = 10; // y: 0 ~ 9

    public GameObject tilePrefab;
    public GameObject playTilePrefab;

    //Outer, Inner Positions
    [HideInInspector] public List<Vector2Int> outerPositions = new List<Vector2Int>();
    [HideInInspector] public List<Vector2Int> innerPositions = new List<Vector2Int>();

    //Cards Count
    [HideInInspector]
    public Dictionary<PlayTileType, int> cardCounts = new Dictionary<PlayTileType, int>()
    {
        { PlayTileType.Dirt, 20 },
        { PlayTileType.Trap, 4 },
        { PlayTileType.Detection, 5 },
        { PlayTileType.Digging, 5 },
        { PlayTileType.Move, 5 },
        { PlayTileType.Gold4, 3 },
        { PlayTileType.Gold8, 2 },
        { PlayTileType.Score1, 10 },
        { PlayTileType.Score2, 4 },
        { PlayTileType.TA, 2 },
        { PlayTileType.TB, 2 },
        { PlayTileType.TC, 2 },
        { PlayTileType.TD, 2 },
        { PlayTileType.TX, 3 },
        { PlayTileType.TY, 3 }
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateBoard(); 
    }

    void CreateBoard()
    {
        // Center the board position at start
        float xOffset = (width - 1) / 2f;
        float yOffset = (height - 1) / 2f;
        
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // Deactivate corner tiles
                bool isCorner =
                    (x == 0 && y == 0) ||
                    (x == width -1 && y == 0) ||
                    (x == 0 && y == height -1) ||
                    (x == width -1 && y == height -1);

                // Actual display position of the board
                Vector3 position = new Vector3(
                    x - xOffset,
                    -(y - yOffset),
                    0
                );

                GameObject tileObj = Instantiate(
                    tilePrefab,
                    position,
                    Quaternion.identity,
                    transform
                );

                //Outer, Inner
                bool isOuter = (x == 0 || x == width - 1 || y == 0 || y == height - 1);
                if (isOuter)
                    outerPositions.Add(new Vector2Int(x, y));
                else
                    innerPositions.Add(new Vector2Int(x, y));

                Tile tile = tileObj.GetComponent<Tile>();
                tile.SetData(x, y, !isCorner);

                // Áß¾Ó 4Ä­ Á¦¿Ü
                bool isCenter =
                    (x == width / 2 - 1 || x == width / 2) &&
                    (y == height / 2 - 1 || y == height / 2);

                if (!isCenter && !isCorner)
                {
                    GameObject playTileObj = Instantiate(
                        playTilePrefab,
                        tileObj.transform
                    );

                    playTileObj.transform.localPosition = Vector3.zero;

                    PlayTile playTile = playTileObj.GetComponent<PlayTile>();

                    PlayTileType randomType =
                        (PlayTileType)Random.Range(
                            0,
                            System.Enum.GetValues(typeof(PlayTileType)).Length
                        );

                    playTile.SetType(randomType);
                }
            }
        }

        Debug.Log("Outer positions: " + string.Join(", ", outerPositions));
        Debug.Log("Inner positions: " + string.Join(", ", innerPositions));
        Debug.Log($"Outer positions count: {outerPositions.Count}");
        Debug.Log($"Inner positions count: {innerPositions.Count}");
    }
}
