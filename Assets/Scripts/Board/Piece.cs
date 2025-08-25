using UnityEngine;

public class Piece : MonoBehaviour {
    public const int None = 0;
    public const int King = 1;
    public const int Pawn = 2;
    public const int Knight = 3;
    public const int Bishop = 4;
    public const int Rook = 5;
    public const int Queen = 6;

    public const int White = 0;
    public const int Black = 8;

    public const int WhiteKing = King | White;
    public const int WhitePawn = Pawn | White;
    public const int WhiteKnight = Knight | White;
    public const int WhiteBishop = Bishop | White;
    public const int WhiteRook = Rook | White;
    public const int WhiteQueen = Queen | White;

    public const int BlackKing = King | Black;
    public const int BlackPawn = Pawn | Black;
    public const int BlackKnight = Knight | Black;
    public const int BlackBishop = Bishop | Black;
    public const int BlackRook = Rook | Black;
    public const int BlackQueen = Queen | Black;

    public const int pieceMask = 0b0111;
    public const int colourMask = 0b1000;

    public static bool IsColour(int piece, int colour) => (piece & colourMask) == colour && piece != 0;

    public static int PieceType(int piece) => piece & pieceMask;
}
