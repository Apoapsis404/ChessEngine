using UnityEngine;

public class HighlightHelper {

    public enum HighlightType {
        Bitboard = 0,
        Move = 1
    };

    public enum BitBoardSelector {
        White = Piece.White,
        Black = Piece.Black,
        WhitePawn = Piece.WhitePawn,
        BlackPawn = Piece.BlackPawn,
        WhiteBishop = Piece.WhiteBishop,
        BlackBishop = Piece.BlackBishop,
        WhiteKnight = Piece.WhiteKnight,
        BlackKnight = Piece.BlackKing,
        WhiteRook = Piece.WhiteRook,
        BlackRook = Piece.BlackRook,
        WhiteQueen = Piece.WhiteQueen,
        BlackQueen = Piece.BlackQueen,
        WhiteKing = Piece.WhiteKing,
        BlackKing = Piece.BlackKing,
        Empty = 16,
        Occupied = 17,
        WhiteAttack = 18,
        BlackAttack = 19,
        DrawSpesificBoard = 20,
        AttacksToBoard = 21,
        HighlightBetween = 22
    };

    public enum PieceToMove {
        All = 0,
        Pawn = Piece.Pawn,
        Bishop = Piece.Bishop,
        Knight = Piece.Knight,
        Rook = Piece.Rook,
        Queen = Piece.Queen,
        King = Piece.King,
        Captures = 8
    };
}
