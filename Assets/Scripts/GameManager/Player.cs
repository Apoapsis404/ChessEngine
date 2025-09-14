using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(GameManager))]
public class Player : MonoBehaviour {

    public enum InputState {
        None,
        PieceSelected,
        DraggingPiece
    };

    [SerializeField]
    InputState currentInput;

    Camera cam;
    GameManager gameManager;

    [SerializeField]
    Move move;

    Board board;

    BoardUI boardUI;

    public void Start() {
        Debug.Log("Started Player");
        cam = Camera.main;
        currentInput = InputState.None;
        gameManager = GetComponent<GameManager>();
        move = new(0, 0);
        boardUI = FindFirstObjectByType<BoardUI>();
        board = boardUI.board;
    }

    public void Update() {
        HandleInput();
    }

    public void HandleInput() {

        Vector2 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        //Debug.Log(mousePos);

        if (currentInput == InputState.None) {
            HandlePieceSelection(mousePos);
        } else if (currentInput == InputState.DraggingPiece) {
            HandleDraggingPiece(mousePos);
        } else if (currentInput == InputState.PieceSelected) {
            HandleSelectedPiece(mousePos);
        }
    }

    void HandlePieceSelection(Vector2 mousePos) {
        if (Input.GetMouseButtonDown(0)) {
            //Debug.Log("Handle Piece Selection");
            int index = Coordinate.IndexFromMousePos(mousePos);
            //Debug.Log(index);
            if (index == -1 || boardUI.GetPieceFromIndex(index) == 0 || Piece.IsColour(boardUI.GetPieceFromIndex(index), board.whiteToMove ? Piece.Black : Piece.White)) {
                return;
            }
            move.moveValue = 0;
            currentInput = InputState.PieceSelected;
            //board.pieceToMove = (HighlightHelper.PieceToMove)(boardUI.GetPieceFromIndex(index) & Piece.pieceMask);
            move.SetFrom(index);
        }
    }

    void HandleDraggingPiece(Vector2 mousePos) {
        return;
    }

    void HandleSelectedPiece(Vector2 mousePos) {
        if (Input.GetMouseButtonDown(0)) {
            //Debug.Log("Handle Selected Piece");
            int index = Coordinate.IndexFromMousePos(mousePos);

            currentInput = InputState.None;
            if (index == -1 || index == move.GetFrom()) {
                return;
            }
            move.SetTo(index);
            int from = move.GetFrom();
            int to = move.GetTo();
            //Debug.Log(boardUI.GetPieceFromIndex(from) == Piece.WhitePawn);
            //Debug.Log(Coordinate.RankFromIndex(to).ToString() + ", " + Coordinate.FileFromIndex(to).ToString() + ", " + ((board.currentState & Board.enPassantFileMask) >> 4).ToString());
            if (board.Square[index] != 0) {
                //Debug.Log("Setting Capture");
                move.SetFlag(Move.CapturesFlag);
            } else if ((Coordinate.RankFromIndex(from) == 1 && Coordinate.RankFromIndex(to) == 3 && boardUI.GetPieceFromIndex(from) == Piece.WhitePawn) ||
                        (Coordinate.RankFromIndex(from) == 6 && Coordinate.RankFromIndex(to) == 4 && boardUI.GetPieceFromIndex(from) == Piece.BlackPawn)) {
                move.SetFlag(Move.DoublePawnPushFlag);
                //Debug.Log("Setting Double Pawn Push");
            } else if (boardUI.GetPieceFromIndex(from) == Piece.WhiteKing && from == 4 && to == 6 && board.Square[7] == Piece.WhiteRook) {
                move.SetFlag(Move.KingCasleFlag);
            } else if (boardUI.GetPieceFromIndex(from) == Piece.WhiteKing && from == 4 && to == 2 && board.Square[0] == Piece.WhiteRook) {
                move.SetFlag(Move.QueenCasleFlag);
            } else if (boardUI.GetPieceFromIndex(from) == Piece.BlackKing && from == 60 && to == 62 && board.Square[63] == Piece.BlackRook) {
                move.SetFlag(Move.KingCasleFlag);
            } else if (boardUI.GetPieceFromIndex(from) == Piece.BlackKing && from == 60 && to == 58 && board.Square[56] == Piece.BlackRook) {
                move.SetFlag(Move.QueenCasleFlag);
            } else if ((Coordinate.RankFromIndex(to) == 7 && boardUI.GetPieceFromIndex(from) == Piece.WhitePawn) ||
                        (Coordinate.RankFromIndex(to) == 0 && boardUI.GetPieceFromIndex(from) == Piece.BlackPawn)) {
                // For now always promote to queen
                Debug.Log("Setting queen Promotion");
                move.SetFlag(Move.QueenPromotionFlag);
            } else if ((Coordinate.RankFromIndex(to) == 7 && boardUI.GetPieceFromIndex(from) == Piece.WhitePawn && board.Square[index] != 0) ||
                        (Coordinate.RankFromIndex(to) == 0 && boardUI.GetPieceFromIndex(from) == Piece.BlackPawn && board.Square[index] != 0)) {
                Debug.Log("Setting Queen Promotion Capture");
                move.SetFlag(Move.QueenPromotionCaptureFlag);
            } else if (boardUI.GetPieceFromIndex(from) == Piece.WhitePawn && Coordinate.RankFromIndex(to) == 5 && Coordinate.FileFromIndex(to) == ((board.currentState & Board.enPassantFileMask) >> 4) - 1) {
                move.SetFlag(Move.EnPassantCaptureFlag);
                //Debug.Log("Setting En Passant");
            } else if (boardUI.GetPieceFromIndex(from) == Piece.BlackPawn && Coordinate.RankFromIndex(to) == 2 && Coordinate.FileFromIndex(to) == ((board.currentState & Board.enPassantFileMask) >> 4) - 1) {
                move.SetFlag(Move.EnPassantCaptureFlag);
            }
            //Debug.Log(System.Convert.ToString(move.moveValue, 2).PadLeft(16, '0'));
            board.MakeMove(move);
            move.moveValue = 0;
        }
    }
}
