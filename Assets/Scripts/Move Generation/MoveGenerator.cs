using System.Collections.Generic;
using UnityEngine;

public class MoveGenerator {
    Board board;
    public List<Move> moves;
    bool whiteToMove;

    public MoveGenerator(Board board) {
        this.board = board;
        moves = new List<Move>();
        whiteToMove = board.whiteToMove;

        Move move = new(22829);
        moves.Add(move);
    }
}
