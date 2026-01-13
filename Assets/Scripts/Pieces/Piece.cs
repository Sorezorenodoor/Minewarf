using UnityEngine;

public class Piece : MonoBehaviour
{
    public int currentX;
    public int currentY;

    public void SetPosition(int x, int y)
    { 
        currentX = x;
        currentY = y;
        transform.position = new Vector3(x, y, 0);
    }
}
