using UnityEngine;

public class Perft : MonoBehaviour {

    public Board board;
    CalculateMoveArrays calcMoveArrays;

    void Awake() {
        calcMoveArrays = FindAnyObjectByType<CalculateMoveArrays>();
        board = new Board();
        int re = calcMoveArrays.ReadInCalcs();
        board.calcMoveArrays = calcMoveArrays;
    }

    void Start() {
    }

    public void SingleTest(string fen, int depth) {
        StartTest(fen, depth);
    }

    public void Suite(string fen, int depth) {
        for (int i = 1; i <= depth; i++) {
            StartTest(fen, i);
        }
    }

    void StartTest(string fen, int depth) {
        Debug.Log("Starting Perft test with FEN: " + fen + " to depth: " + depth);
        float now = Time.realtimeSinceStartup;

        board.InitializeBoard(fen);
        board.moveGen = new MoveGenerator(board);
        board.moveGen.GenerateMoves();
        long nodes = PerftTest(depth, board);
        Debug.Log("Perft " + depth + " : " + nodes);
        Debug.Log("Perft test took: " + (Time.realtimeSinceStartup - now).ToString() + " seconds!");
    }

    public long PerftTest(int depth, Board board) {
        //Debug.Log("PerftTest depth: " + depth);
        if (depth == 0) {
            return 1;
        }
        long moves = 0;
        foreach (Move move in board.moveGen.moves) {
            Board newBoard = CopyMake(board, move);
            newBoard.moveGen.GenerateMoves();
            moves += PerftTest(depth - 1, newBoard);
        }
        return moves;
    }

    Board CopyMake(Board board, Move move) {
        Board newBoard = board.Copy();
        newBoard.MakeMove(move);
        return newBoard;
    }

}
