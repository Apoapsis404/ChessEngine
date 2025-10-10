using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour {

    public int[] Square;
    public int[] kingSquare;
    public int moveCount;
    public bool whiteToMove;

    //GameState
    public List<uint> stateHistory = new();
    public uint currentState;

    //Rights Masks
    public const uint castlingRightsMask = 0b00001111;
    public const uint enPassantFileMask = 0b11110000;
    public const uint capturedPieceMask = 0x0000FF00;
    public const uint halfMoveClockMask = 0xFFFF0000;


    [HideInInspector]
    public BitBoard bitBoard;


    FenUtility.PosInfo startPosInfo;

    List<Move> movesHistory = new();

    public MoveGenerator moveGen;

    public CalculateMoveArrays calcMoveArrays;
    [SerializeField] bool readInCalcs = false;
    public bool saveToFile = false;

    void Awake() {
        calcMoveArrays = FindFirstObjectByType<CalculateMoveArrays>();
        Square = new int[64];
        kingSquare = new int[2];
        moveCount = 0;
        currentState = 0;

        //Timing Calcs
        Debug.Log("Starting Timer!");
        float now = Time.realtimeSinceStartup;
        HandleCalcs();
        Debug.Log("Calcing took: " + (Time.realtimeSinceStartup - now).ToString() + " seconds!");

        InitializeBoard();
    }

    void InitializeBoard(string fen = FenUtility.StartPositionFEN) {
        LoadPosition(fen);
        bitBoard = new BitBoard(Square);
        stateHistory.Add(currentState);
        SetKingSquares();

        moveGen = new MoveGenerator(this);
        moveGen.GenerateMoves();
    }

    void SetKingSquares() {
        kingSquare[0] = MoveGenerator.TrailingZeroCount(bitBoard.pieceBB[Piece.WhiteKing]);
        kingSquare[1] = MoveGenerator.TrailingZeroCount(bitBoard.pieceBB[Piece.BlackKing]);
    }

    void HandleCalcs() {
        if (!readInCalcs) {
            calcMoveArrays.Calculate(saveToFile);
            return;
        }

        int ret = calcMoveArrays.ReadInCalcs();
        if (ret != 0) {
            calcMoveArrays.Calculate(true);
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

        if (Piece.PieceType(piece) == Piece.King) {
            kingSquare[whiteToMove ? 0 : 1] = to;
        }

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

        currentState |= (uint)(move.IsCapture() || Piece.PieceType(piece) == Piece.Pawn ? 0 : ((currentState & halfMoveClockMask) >> 16) + 1) << 16;

        whiteToMove = !whiteToMove;
        movesHistory.Add(move);
        stateHistory.Add(currentState);
        moveGen.GenerateMoves();
        //RedrawBoard();
    }

    public void UnmakeMove() {

    }

    public Board Copy() {
        Board newBoard = new() {
            Square = (int[])Square.Clone(),
            kingSquare = (int[])kingSquare.Clone(),
            stateHistory = new List<uint>(stateHistory),
            currentState = currentState,
            bitBoard = bitBoard.Copy()
        };
        newBoard.moveGen = new MoveGenerator(newBoard);
        newBoard.movesHistory = new List<Move>(movesHistory);
        return newBoard;
    }

    public uint GetHalfMoveClock(uint currentState) {
        return (currentState & halfMoveClockMask) >> 16;
    }

}

