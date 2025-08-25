using UnityEngine;

public class Move {

    readonly int from;
    readonly int to;
    readonly Piece piece;

    public Move(int from, int to, Piece piece) {
        this.from = from;
        this.to = to;
        this.piece = piece;
    }
}
