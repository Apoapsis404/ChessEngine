using UnityEngine;

public class Board : MonoBehaviour {


    public Color lightCol;
    public Color darkCol;

    MeshRenderer[,] squareRenderers;
    SpriteRenderer[,] squarePieceRenderers;

    [SerializeField]
    PieceTheme pieceTheme;

    public int[] Square;

    BitBoard bitBoard;


    FenUtility.PosInfo startPosInfo;


    void Start()
    {
        Square = new int[64];
        CreateGraphicalBoard();
        LoadPosition(FenUtility.StartPositionFEN);
        bitBoard = new BitBoard(Square);
    }

    public Board() {
    }

    void CreateGraphicalBoard() {

        Shader squareShader = Shader.Find("Unlit/Color");
        squareRenderers = new MeshRenderer[8, 8];
        squarePieceRenderers = new SpriteRenderer[8, 8];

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

                SpriteRenderer pieceRenderer = new GameObject("Piece").AddComponent<SpriteRenderer>();
                pieceRenderer.transform.parent = square;
                pieceRenderer.transform.position = PositionFromCoord(file, rank);
                pieceRenderer.transform.localScale = Vector3.one * 100 / (2000 / 6f);
                squarePieceRenderers[file, rank] = pieceRenderer;
            }
        }
    }

    public void LoadPosition(string fen) {
        FenUtility.PosInfo posInfo = FenUtility.PositionFromFen(fen);
        LoadPosition(posInfo);
    }

    public void LoadPosition(FenUtility.PosInfo posInfo) {
        startPosInfo = posInfo;

        for (int i = 0; i < 64; i++) {
            int piece = posInfo.squares[i];
            int pieceType = Piece.PieceType(piece);
            //int colourIndex = Piece.IsColour(piece, Piece.White) ? WhiteIndex : BlackIndex;

            if (piece != Piece.None) {
                Square[i] = piece;
            }

        }
        RedrawBoard();
    }

    public void MakeMove(Move move) {
        int hold = Square[move.moveValue & Move.startSquareMask];
        Square[move.moveValue & Move.startSquareMask] = Piece.None;
        //Debug.Log(System.Convert.ToString((move.moveValue & Move.endSquareMask) >> 6, 2).PadLeft(16, '0'));
        Square[(move.moveValue & Move.endSquareMask) >> 6] = hold;
        RedrawBoard();
    }

    public void RedrawBoard() {
        for (int rank = 0; rank < 8; rank++) {
            for (int file = 0; file < 8; file++) {
                bool isLightSquare = (file + rank) % 2 != 0;
                squareRenderers[file, rank].material.color = (isLightSquare) ? lightCol : darkCol;
                int idx = IndexFromFileAndRank(file, rank);
                squarePieceRenderers[file, rank].sprite = pieceTheme.GetPieceSprite(Square[idx]);
            }

        }
    }

    public string SquareNameFromCoordinate(int rank, int file) {
        const string fileNames = "abcdefgh";
        //const string rankNames = "12345678";
        return fileNames[file] + "" + (rank + 1);
    }

    public Vector3 PositionFromCoord(int file, int rank, float depth = 0) {
        return new(-3.5f + file, -3.5f + rank, depth);
    }

    public int IndexFromFileAndRank(int file, int rank) {
        return rank * 8 + file;
    }

    public int GetPieceFromIndex(int index) {
        return Square[index];
    }

}

