using UnityEngine;

//TA = Treasure A
public enum PlayTileType 
{
    Dirt,
    Trap,
    Detection,
    Digging,
    Move,
    Gold4,
    Gold8,
    Score1,
    Score2,
    TA,
    TB,
    TC,
    TD,
    TX,
    TY
}

public class PlayTile : MonoBehaviour
{
    public void SetType(PlayTileType newType) 
    {
        type = newType;
    }
    
    [Header("Tile Info")]
    public PlayTileType type; //Can choose on Inspector
    public bool isRevealed = false; //Tile Front or Back

    private void OnMouseDown()
    {
        Debug.Log($"PlayTile Clicked : {type}, Revealed = {isRevealed}");
    }
}
