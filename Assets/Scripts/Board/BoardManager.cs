using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public int width = 8; // x: 0 ~ 7
    public int height = 10; // y: 0 ~ 9

    public GameObject tilePrefab;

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

                Tile tile = tileObj.GetComponent<Tile>();
                tile.SetData(x, y, !isCorner);
            }
        }
    }
}
