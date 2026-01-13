using UnityEngine;

public class Tile : MonoBehaviour
{
    public int x;
    public int y;

    public bool isActive = true;

    public void SetData(int x, int y, bool active)
    { 
        this.x = x;
        this.y = y;
        this.isActive = active;

        gameObject.SetActive(active);
    }
}
