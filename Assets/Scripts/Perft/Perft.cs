using System.Collections.Generic;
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
        PerftResult perftResult = PerftTest(depth, board);
        Debug.Log(perftResult.ToString());
        Debug.Log("Perft test took: " + (Time.realtimeSinceStartup - now).ToString() + " seconds!");
    }

    public PerftResult PerftTest(int depth, Board board) {
        //Debug.Log("PerftTest depth: " + depth);
        if (depth == 1) {
            return PerftResultFromMoves(board.moveGen.moves);
        }
        PerftResult perftResult = new() { depth = depth, nodes = 0 };
        for (int i = 0; i < board.moveGen.moves.numMoves; i++) {
            Board newBoard = CopyMake(board, board.moveGen.moves.moves[i]);
            newBoard.moveGen.GenerateMoves();
            //perftResult += PerftResultFromMove(move);
            perftResult += PerftTest(depth - 1, newBoard);
        }
        return perftResult;
    }

    public void MoveGenerationSpeedTest(string fen, int iterations) {
        board.InitializeBoard(fen);
        board.moveGen = new MoveGenerator(board);
        int nodes = 0;
        float now = Time.realtimeSinceStartup;
        for (int i = 0; i < iterations; i++) {
            board.moveGen.GenerateMoves();
            nodes += board.moveGen.moves.numMoves;
        }
        Debug.Log("Generated " + nodes + " moves across " + iterations + " iterations.");
        Debug.Log("Move generation speed test took: " + (Time.realtimeSinceStartup - now).ToString() + " seconds!");

    }

    Board CopyMake(Board board, Move move) {
        Board newBoard = board.Copy();
        newBoard.MakeMove(move);
        return newBoard;
    }

    public struct PerftResult {
        public int depth;
        public long nodes;
        public float Captures;
        public float EnPassants;
        public float Castles;
        public float Promotions;

        public static PerftResult operator +(PerftResult a, PerftResult b) {
            return new PerftResult {
                depth = a.depth,
                nodes = a.nodes + b.nodes,
                Captures = a.Captures + b.Captures,
                EnPassants = a.EnPassants + b.EnPassants,
                Castles = a.Castles + b.Castles,
                Promotions = a.Promotions + b.Promotions
            };
        }


        public override string ToString() {
            return "Depth: " + depth + " Nodes: " + nodes + " Captures: " + Captures + " EnPassants: " + EnPassants + " Castles: " + Castles + " Promotions: " + Promotions;
        }
    }

    public PerftResult PerftResultFromMove(Move move) {
        PerftResult result = new PerftResult { nodes = 1 };
        if (move.IsCapture()) result.Captures = 1;
        if (move.IsEnPassant()) result.EnPassants = 1;
        if (move.IsCastle()) result.Castles = 1;
        if (move.IsPromotion()) result.Promotions = 1;
        return result;
    }

    public PerftResult PerftResultFromMoves(MoveGenerator.Generate moves) {
        PerftResult result = new PerftResult { nodes = moves.numMoves };
        foreach (Move move in moves.moves) {
            if (move.IsCapture()) result.Captures++;
            if (move.IsEnPassant()) result.EnPassants++;
            if (move.IsCastle()) result.Castles++;
            if (move.IsPromotion()) result.Promotions++;
        }
        return result;
    }

}
