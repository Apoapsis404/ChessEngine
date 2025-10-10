using UnityEngine;

public class Perft : MonoBehaviour {

    Board board;
    CalculateMoveArrays calcMoveArrays;

    void Awake() {
        calcMoveArrays = FindAnyObjectByType<CalculateMoveArrays>();
        calcMoveArrays.ReadInCalcs();
        board = new Board();
        board.calcMoveArrays = calcMoveArrays;
    }

    void Start() {
        StartTest(FenUtility.StartPositionFEN, 1);
    }


    void StartTest(string fen, int depth) {
        board.InitializeBoard(fen);
        board.moveGen = new MoveGenerator(board);
        board.moveGen.GenerateMoves();
        long nodes = PerftTest(depth, board);
        Debug.Log("Perft " + depth + " : " + nodes);

    }

    public long PerftTest(int depth, Board board) {
        if (depth == 0) {
            return 0;
        }
        long moves = 0;
        foreach (Move move in board.moveGen.moves) {
            Board newBoard = CopyMake(board, move);
            newBoard.moveGen.GenerateMoves();
            moves += 1 + PerftTest(depth - 1, newBoard);
        }
        return moves;
    }

    Board CopyMake(Board board, Move move) {
        Board newBoard = board.Copy();
        newBoard.MakeMove(move);
        return newBoard;
    }

}
