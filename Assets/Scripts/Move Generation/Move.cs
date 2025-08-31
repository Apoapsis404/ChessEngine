using UnityEngine;
[System.Serializable]
public class Move {

    public int from;
    public int to;
    //public readonly Piece piece;

    public Move(int from, int to) {
        this.from = from;
        this.to = to;
        //this.piece = piece;
    }
}
