using UnityEngine;
using System;

public class BitBoard
{

    public ulong[] pieceBB;
    public ulong occupiedBB;
    public ulong emptyBB;

    public BitBoard(int[] squares)
    {
        pieceBB = new ulong[15];
        GetPieceBitBoard(squares);
        occupiedBB = GetOccupiedBitBoard();
        emptyBB = GetEmptyBitBoard();
        Debug.Log(System.Convert.ToString((long)pieceBB[0], 2).PadLeft(64, '0'));
    }

    void GetPieceBitBoard(int[] squares)
    {
        for (int i = 0; i < 64; i++)
        {
            Debug.Log(Piece.BlackKing);
            switch (squares[i])
            {
                //King Pawn Knight Bishop Rook Queen
                case Piece.WhiteKing:
                    pieceBB[Piece.WhiteKing] |= (ulong)0b1 << i;
                    break;
                case Piece.WhitePawn:
                    pieceBB[Piece.WhitePawn] |= (ulong)0b1 << i;
                    break;
                case Piece.WhiteKnight:
                    pieceBB[Piece.WhiteKnight] |= (ulong)0b1 << i;
                    break;
                case Piece.WhiteBishop:
                    pieceBB[Piece.WhiteBishop] |= (ulong)0b1 << i;
                    break;
                case Piece.WhiteRook:
                    pieceBB[Piece.WhiteRook] |= (ulong)0b1 << i;
                    break;
                case Piece.WhiteQueen:
                    pieceBB[Piece.WhiteQueen] |= (ulong)0b1 << i;
                    break;
                case Piece.BlackKing:
                    pieceBB[Piece.BlackKing] |= (ulong)0b1 << i;
                    break;
                case Piece.BlackPawn:
                    pieceBB[Piece.BlackPawn] |= (ulong)0b1 << i;
                    break;
                case Piece.BlackKnight:
                    pieceBB[Piece.BlackKnight] |= (ulong)0b1 << i;
                    break;
                case Piece.BlackBishop:
                    pieceBB[Piece.BlackBishop] |= (ulong)0b1 << i;
                    break;
                case Piece.BlackRook:
                    pieceBB[Piece.BlackRook] |= (ulong)0b1 << i;
                    break;
                case Piece.BlackQueen:
                    pieceBB[Piece.BlackQueen] |= (ulong)0b1 << i;
                    break;
            }
        }
        pieceBB[Piece.White] = pieceBB[Piece.WhiteKing] | pieceBB[Piece.WhitePawn] | pieceBB[Piece.WhiteKnight] | pieceBB[Piece.WhiteBishop] | pieceBB[Piece.WhiteRook] | pieceBB[Piece.WhiteQueen];
        pieceBB[Piece.Black] = pieceBB[Piece.BlackKing] | pieceBB[Piece.BlackPawn] | pieceBB[Piece.BlackKnight] | pieceBB[Piece.BlackBishop] | pieceBB[Piece.BlackRook] | pieceBB[Piece.BlackQueen];
    }

    ulong GetOccupiedBitBoard()
    {
        return pieceBB[Piece.White] | pieceBB[Piece.Black];
    }

    ulong GetEmptyBitBoard()
    {
        return ~occupiedBB;
    }

}
