using Unity.Collections;
using UnityEngine;

public class Coordinate {
    public static int IndexFromMousePos(Vector2 mousePos) {
        int x = Mathf.FloorToInt(mousePos.x) + 4;
        int y = Mathf.FloorToInt(mousePos.y) + 4;
        int index = 8 * y + x;

        return Mathf.Min(x, y) < 0 || Mathf.Max(x, y) > 7 ? -1 : index;
    }
}
