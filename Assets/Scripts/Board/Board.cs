using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour {


    public Color lightCol;
    public Color darkCol;

    MeshRenderer[,] squareRenderers;
    SpriteRenderer[,] squarePieceRenderers;

    [SerializeField]
    PieceTheme pieceTheme;

    public int[] Square;
    public int moveCount;
    public int plyCount;
    public bool whiteToMove;

    //GameState
    public List<uint> stateHistory = new();
    public uint currentState;

    //Rights Masks
    public const uint castlingRightsMask = 0b1111;
    public const uint enPassantFileMask = 0b111;


    [HideInInspector]
    public BitBoard bitBoard;

    [HideInInspector]
    public BitBoard.BitBoardSelector bitBoardSelector;


    FenUtility.PosInfo startPosInfo;

    List<Move> moves = new();


    void Start() {
        Square = new int[64];
        moveCount = 0;
        currentState = 0;
        CreateGraphicalBoard();
        LoadPosition(FenUtility.StartPositionFEN);
        bitBoard = new BitBoard(Square);
        stateHistory.Add(currentState);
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
            enPassantFile &= (uint)(to + (whiteToMove ? -8 : 8));
        }
        currentState |= (enPassantFile << 4) | castlingRights;
        if (!whiteToMove) {
            moveCount += 1;
        }
        whiteToMove = !whiteToMove;
        moves.Add(move);
        stateHistory.Add(currentState);
        //RedrawBoard();
    }

    public void UnmakeMove() {

    }

    public void RedrawBoard() {
        for (int rank = 0; rank < 8; rank++) {
            for (int file = 0; file < 8; file++) {
                bool isLightSquare = (file + rank) % 2 != 0;
                squareRenderers[file, rank].material.color = (isLightSquare) ? lightCol : darkCol;
                int idx = Coordinate.IndexFromFileAndRank(file, rank);
                squarePieceRenderers[file, rank].sprite = pieceTheme.GetPieceSprite(Square[idx]);
                squarePieceRenderers[file, rank].transform.localScale = Vector3.one * 100 / (2000 / 6f);
            }

        }
    }

    public Sprite oneSprite;
    public Sprite zeroSprite;

    public void DrawBitBoard(int pieceBBIdx) {
        ulong bb = 0;
        if (pieceBBIdx == 16) {
            bb = bitBoard.emptyBB;
        } else if (pieceBBIdx == 17) {
            bb = bitBoard.occupiedBB;
        } else {
            bb = bitBoard.pieceBB[pieceBBIdx];
        }

        for (int rank = 0; rank < 8; rank++) {
            for (int file = 0; file < 8; file++) {
                int idx = Coordinate.IndexFromFileAndRank(file, rank);
                squarePieceRenderers[file, rank].sprite = ((bb >> idx) & 0b1) == 1 ? oneSprite : zeroSprite;
                squarePieceRenderers[file, rank].transform.localScale = Vector3.one * 3;

            }
        }
    }

    public int GetPieceFromIndex(int index) {
        return Square[index];
    }

}

