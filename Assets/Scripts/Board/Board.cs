using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour {


    public Color lightCol;
    public Color darkCol;

    MeshRenderer[,] squareRenderers;
    SpriteRenderer[,] squarePieceRenderers;
    SpriteRenderer[,] highlightRenderers;

    [SerializeField]
    PieceTheme pieceTheme;

    [SerializeField]
    HighlightTheme highlightTheme;

    public int[] Square;
    public int moveCount;
    public int plyCount;
    public bool whiteToMove;

    //GameState
    public List<uint> stateHistory = new();
    public uint currentState;

    //Rights Masks
    public const uint castlingRightsMask = 0b00001111;
    public const uint enPassantFileMask = 0b11110000;


    [HideInInspector]
    public BitBoard bitBoard;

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

    FenUtility.PosInfo startPosInfo;

    List<Move> movesHistory = new();

    MoveGenerator[] moveGen;

    public CalculateMoveArrays calcMoveArrays;

    void Start() {
        Square = new int[64];
        moveCount = 0;
        currentState = 0;
        CreateGraphicalBoard();
        LoadPosition(FenUtility.StartPositionFEN);
        bitBoard = new BitBoard(Square);
        stateHistory.Add(currentState);

        calcMoveArrays = FindFirstObjectByType<CalculateMoveArrays>();

        moveGen = new MoveGenerator[2];
        moveGen[0] = new MoveGenerator(this, true);
        moveGen[1] = new MoveGenerator(this, false);

        moveGen[0].GenerateMoves();
        moveGen[1].GenerateMoves();

        highlight = false;

    }

    public Board() {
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

    public void LoadPosition(string fen) {
        FenUtility.PosInfo posInfo = FenUtility.PositionFromFen(fen);
        LoadPosition(posInfo);
    }

    public void LoadPosition(FenUtility.PosInfo posInfo) {
        startPosInfo = posInfo;

        whiteToMove = posInfo.whiteToMove;
        currentState = posInfo.state;
        moveCount = posInfo.moveCount;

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
        int to = move.GetTo();
        int from = move.GetFrom();

        uint castlingRights = currentState & castlingRightsMask;
        uint enPassantFile = (currentState >> 4) & enPassantFileMask;

        currentState = 0;

        //Debug.Log(string.Format("From {0} To {1}. Target: {4} Is Capture: {2}. MoveValue: {3}", from, to, move.IsFlag(Move.CapturesFlag), System.Convert.ToString(move.moveValue, 2).PadLeft(16, '0'), Square[to]));
        //Debug.Log(System.Convert.ToString(move.moveValue & Move.CapturesFlag, 2).PadLeft(4, '0'));

        int piece = Square[from];
        int cpiece = Square[to];
        currentState |= (uint)cpiece << 7;

        if (move.IsFlag(Move.EnPassantCaptureFlag)) {
            int epPawnIdx = whiteToMove ? to - 8 : to + 8;
            cpiece = Square[epPawnIdx];
            Square[epPawnIdx] = Piece.None;
        }
        if (move.IsPromotion()) {
            Debug.Log("Is promotion");
            piece = whiteToMove ? Piece.WhiteQueen : Piece.BlackQueen;
        }
        bitBoard.MakeMove(move, piece, cpiece);

        int hold = Square[from];

        Square[from] = Piece.None;
        Square[to] = hold;

        //Update state
        if (move.IsFlag(Move.KingCasleFlag)) {
            castlingRights &= unchecked((uint)~0b1 << (whiteToMove ? 3 : 1));
        } else if (move.IsFlag(Move.QueenCasleFlag)) {
            castlingRights &= unchecked((uint)~0b1 << (whiteToMove ? 2 : 0));
        }

        if (move.IsFlag(Move.DoublePawnPushFlag)) {
            enPassantFile = (uint)Coordinate.FileFromIndex(to) + 1;
        }


        currentState |= (enPassantFile << 4) | castlingRights;
        if (!whiteToMove) {
            moveCount += 1;
        }
        whiteToMove = !whiteToMove;
        movesHistory.Add(move);
        stateHistory.Add(currentState);
        moveGen[whiteToMove ? 0 : 1].GenerateMoves();
        plyCount += 1;
        //RedrawBoard();
    }

    public void UnmakeMove() {

    }


    public void RedrawBoard() {
        if (highlight) {
            highlightSquares = new int[64];
            switch (highlightType) {
                case HighlightHelper.HighlightType.Bitboard:
                    DrawBitBoard((int)bitBoardSelector);
                    break;
                case HighlightHelper.HighlightType.Move:
                    DrawMoveHighlights(moveGen[whiteToMove ? 0 : 1]);
                    break;
            }
        }

        for (int rank = 0; rank < 8; rank++) {
            for (int file = 0; file < 8; file++) {
                bool isLightSquare = (file + rank) % 2 != 0;
                squareRenderers[file, rank].material.color = (isLightSquare) ? lightCol : darkCol;
                int idx = Coordinate.IndexFromFileAndRank(file, rank);
                squarePieceRenderers[file, rank].sprite = pieceTheme.GetPieceSprite(Square[idx]);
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
        foreach (Move move in moveGen.moves) {
            int to = move.GetTo();
            int from = move.GetFrom();

            if (pieceToMove != 0 && (GetPieceFromIndex(from) & Piece.pieceMask) != ((int)pieceToMove)) {
                continue;
            }

            highlightSquares[from] = 3;
            if (move.IsCapture()) {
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
        return Square[index];
    }
}

