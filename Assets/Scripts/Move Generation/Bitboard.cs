using UnityEngine;
using System;

public class BitBoard {

    public ulong[] pieceBB;
    public ulong occupiedBB;
    public ulong emptyBB;

    public BitBoard(int[] squares) {
        pieceBB = new ulong[15];
        GetPieceBitBoard(squares);
        GetOccupiedBitBoard();
        GetEmptyBitBoard();
        Debug.Log(System.Convert.ToString((long)pieceBB[0], 2).PadLeft(64, '0'));
    }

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
        Occupied = 17
    };

    void GetPieceBitBoard(int[] squares) {
        for (int i = 0; i < 64; i++) {
            Debug.Log(Piece.BlackKing);
            switch (squares[i]) {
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
        GetBlackBitBoard();
        GetWhiteBitBoard();
    }

    void GetWhiteBitBoard() {
        pieceBB[Piece.White] = pieceBB[Piece.WhiteKing] | pieceBB[Piece.WhitePawn] | pieceBB[Piece.WhiteKnight] | pieceBB[Piece.WhiteBishop] | pieceBB[Piece.WhiteRook] | pieceBB[Piece.WhiteQueen];
    }

    void GetBlackBitBoard() {
        pieceBB[Piece.Black] = pieceBB[Piece.BlackKing] | pieceBB[Piece.BlackPawn] | pieceBB[Piece.BlackKnight] | pieceBB[Piece.BlackBishop] | pieceBB[Piece.BlackRook] | pieceBB[Piece.BlackQueen];
    }

    void GetOccupiedBitBoard() {
        occupiedBB = pieceBB[Piece.White] | pieceBB[Piece.Black];
    }

    void GetEmptyBitBoard() {
        emptyBB = ~occupiedBB;
    }

    public void MakeMove(int start, int end, int piece) {
        //Set current position to zero (inverting mask!!)
        pieceBB[piece] &= ~((ulong)1 << start);
        pieceBB[piece] |= (ulong)1 << end;

        GetBlackBitBoard();
        GetWhiteBitBoard();
        GetOccupiedBitBoard();
        GetEmptyBitBoard();
    }

}
