using UnityEngine;

public class BoardUI : MonoBehaviour {

    [SerializeField]
    GameManager gameManager;

    [SerializeField]
    public Board board;

    public BitBoard bitBoard;
    CalculateMoveArrays calcMoveArrays;

    public Color lightCol;
    public Color darkCol;

    MeshRenderer[,] squareRenderers;
    SpriteRenderer[,] squarePieceRenderers;
    SpriteRenderer[,] highlightRenderers;

    [SerializeField]
    PieceTheme pieceTheme;

    [SerializeField]
    HighlightTheme highlightTheme;

    [HideInInspector]
    public HighlightHelper.BitBoardSelector bitBoardSelector;

    [HideInInspector]
    public HighlightHelper.HighlightType highlightType;

    [HideInInspector]
    public HighlightHelper.PieceToMove pieceToMove;

    [HideInInspector]
    public bool highlight;
    int[] highlightSquares = new int[64];

    [HideInInspector]
    public ulong bitBoardHighlight;

    [Range(0, 63)]
    public int attackedSquare = 0;

    public int btwnSq1, btwnSq2;

    bool whiteToMove;

    void Start() {

        gameManager = FindFirstObjectByType<GameManager>();

        whiteToMove = board.whiteToMove;
        bitBoard = board.bitBoard;
        calcMoveArrays = board.calcMoveArrays;

        CreateGraphicalBoard();
        RedrawBoard();
    }

    // Update is called once per frame
    void Update() {
        RedrawBoard();
        whiteToMove = board.whiteToMove;
    }

    void CreateGraphicalBoard() {

        Shader squareShader = Shader.Find("Unlit/Color");
        squareRenderers = new MeshRenderer[8, 8];
        squarePieceRenderers = new SpriteRenderer[8, 8];
        highlightRenderers = new SpriteRenderer[8, 8];

        for (int rank = 0; rank < 8; rank++) {
            for (int file = 0; file < 8; file++) {
                bool isLightSquare = (file + rank) % 2 != 0;

                Transform square = GameObject.CreatePrimitive(PrimitiveType.Quad).transform;
                square.parent = transform;
                square.name = Coordinate.SquareNameFromCoordinate(rank, file);
                square.position = new Vector2(-3.5f + file, -3.5f + rank);
                Material squareMaterial = new(squareShader);
                squareRenderers[file, rank] = square.gameObject.GetComponent<MeshRenderer>();
                squareRenderers[file, rank].material = squareMaterial;
                squareRenderers[file, rank].material.color = (isLightSquare) ? lightCol : darkCol;

                SpriteRenderer pieceRenderer = new GameObject("Piece").AddComponent<SpriteRenderer>();
                pieceRenderer.transform.parent = square;
                pieceRenderer.transform.position = Coordinate.PositionFromCoord(file, rank);
                pieceRenderer.transform.localScale = Vector3.one * 100 / (2000 / 6f);
                squarePieceRenderers[file, rank] = pieceRenderer;

                //Highlight Renderer
                SpriteRenderer highlightRenderer = new GameObject("Empty").AddComponent<SpriteRenderer>();
                highlightRenderer.transform.parent = square;
                highlightRenderer.transform.position = Coordinate.PositionFromCoord(file, rank, -0.5f);
                highlightRenderer.transform.localScale = Vector3.one * 3.1f;
                highlightRenderers[file, rank] = highlightRenderer;
            }
        }
    }

    public void RedrawBoard() {
        if (highlight) {
            highlightSquares = new int[64];
            switch (highlightType) {
                case HighlightHelper.HighlightType.Bitboard:
                    DrawBitBoard((int)bitBoardSelector);
                    break;
                case HighlightHelper.HighlightType.Move:
                    DrawMoveHighlights(board.moveGen);
                    break;
            }
        }

        for (int rank = 0; rank < 8; rank++) {
            for (int file = 0; file < 8; file++) {
                bool isLightSquare = (file + rank) % 2 != 0;
                squareRenderers[file, rank].material.color = (isLightSquare) ? lightCol : darkCol;
                int idx = Coordinate.IndexFromFileAndRank(file, rank);
                squarePieceRenderers[file, rank].sprite = pieceTheme.GetPieceSprite(board.Square[idx]);
                if (highlight) {
                    Highlight(idx, file, rank);
                } else {
                    highlightRenderers[file, rank].sprite = null;
                }
            }
        }
    }

    void Highlight(int idx, int file, int rank) {
        if (highlightSquares[idx] == 0) {
            highlightRenderers[file, rank].sprite = null;
        } else {
            highlightRenderers[file, rank].sprite = highlightTheme.GetHighlightSprite(highlightSquares[idx]);
        }
    }

    void DrawMoveHighlights(MoveGenerator moveGen) {
        foreach (Move move in moveGen.moves.moves) {
            int to = move.GetTo();
            int from = move.GetFrom();

            if (pieceToMove != 0 && (GetPieceFromIndex(from) & Piece.pieceMask) != ((int)pieceToMove)) {
                continue;
            }

            /* if (pieceToMove == HighlightHelper.PieceToMove.Captures && !move.IsCapture()) {
                continue;
            } */

            highlightSquares[from] = 3;
            if (move.IsCapture()) {
                highlightSquares[from] = 4;
                highlightSquares[to] = 1;
            } else {
                highlightSquares[to] = 2;
            }
        }
    }

    public void DrawBitBoard(int pieceBBIdx) {
        ulong bb = 0;
        if (pieceBBIdx == 16) {
            bb = bitBoard.emptyBB;
        } else if (pieceBBIdx == 17) {
            bb = bitBoard.occupiedBB;
        } else if (pieceBBIdx == 18) {
            bb = bitBoard.AttackedSquareBB[0];
        } else if (pieceBBIdx == 19) {
            bb = bitBoard.AttackedSquareBB[1];
        } else if (pieceBBIdx == 20) {
            bb = bitBoardHighlight;
        } else if (pieceBBIdx == 21) {
            bb = board.moveGen.AttacksTo(bitBoard.occupiedBB, attackedSquare);
        } else if (pieceBBIdx == 22) {
            bb = calcMoveArrays.GetInBetween(btwnSq1, btwnSq2);
            bb |= 0b1UL << btwnSq1 | 0b1UL << btwnSq2;
        } else {
            bb = bitBoard.pieceBB[(int)pieceBBIdx];
        }
        for (int rank = 0; rank < 8; rank++) {
            for (int file = 0; file < 8; file++) {
                int idx = Coordinate.IndexFromFileAndRank(file, rank);
                highlightSquares[idx] = ((bb >> idx) & 0b1) == 1 ? 1 : 2;

            }
        }
    }

    public void DrawBitBoard(ulong bb) {
        for (int rank = 0; rank < 8; rank++) {
            for (int file = 0; file < 8; file++) {
                int idx = Coordinate.IndexFromFileAndRank(file, rank);
                highlightSquares[idx] = ((bb >> idx) & 0b1) == 1 ? 1 : 2;

            }
        }
    }

    public int GetPieceFromIndex(int index) {
        return board.Square[index];
    }
}
