using UnityEngine;

public class Board : MonoBehaviour {


    public Color lightCol;
    public Color darkCol;

    MeshRenderer[,] squareRenderers;


    void Start() {
        CreateGraphicalBoard();
    }

    void DrawSquare(Color squareColor, Vector2 position) {
        Texture2D texture2D = new(1, 1);
        GUIStyle squareStyle = new();

        texture2D.SetPixel(0, 0, squareColor);
        texture2D.Apply();
        squareStyle.normal.background = texture2D;
        Rect squarePos = new Rect(position, new Vector2(1, 1));
        GUI.Box(squarePos, GUIContent.none, squareStyle);
    }


    void CreateGraphicalBoard() {

        Shader squareShader = Shader.Find("Unlit/Color");
        squareRenderers = new MeshRenderer[8, 8];

        for (int rank = 0; rank < 8; rank++) {
            for (int file = 0; file < 8; file++) {
                bool isLightSquare = (file + rank) % 2 != 0;

                Transform square = GameObject.CreatePrimitive(PrimitiveType.Quad).transform;
                square.parent = transform;
                square.name = SquareNameFromCoordinate(rank, file);
                square.position = new Vector2(-3.5f + file, -3.5f + rank);
                Material squareMaterial = new(squareShader);
                squareRenderers[file, rank] = square.gameObject.GetComponent<MeshRenderer>();
                squareRenderers[file, rank].material = squareMaterial;
                squareRenderers[file, rank].material.color = (isLightSquare) ? lightCol : darkCol;
            }
        }
    }

    public string SquareNameFromCoordinate(int rank, int file) {
        const string fileNames = "abcdefgh";
        //const string rankNames = "12345678";
        return fileNames[file] + "" + (rank + 1);
    }

}

