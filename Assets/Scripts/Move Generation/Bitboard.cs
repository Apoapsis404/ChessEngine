using UnityEngine;
using System;

public class BitBoard {

    public ulong[] pieceBB;
    public ulong occupiedBB;
    public ulong emptyBB;
    public ulong[] AttackedSquareBB = new ulong[2]; //0 = white, 1 = black


    public BitBoard(int[] squares) {
        UpdateBitBoard(squares);
    }

    public void UpdateBitBoard(int[] squares) {
        pieceBB = new ulong[15];
        GetPieceBitBoard(squares);
        GetOccupiedBitBoard();
        GetEmptyBitBoard(); 
    }

    public BitBoard(ulong[] pieceBB, ulong occupiedBB, ulong emptyBB, ulong[] AttackedSquareBB) {
        this.pieceBB = pieceBB;
        this.occupiedBB = occupiedBB;
        this.emptyBB = emptyBB;
        this.AttackedSquareBB = AttackedSquareBB;
    }


    void GetPieceBitBoard(int[] squares) {
        for (int i = 0; i < 64; i++) {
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

    public void MakeMove(Move move, int piece, int cpiece) {
        ulong fromBB = (ulong)1 << move.GetFrom();
        ulong toBB = (ulong)1 << move.GetTo();
        ulong fromToBB = fromBB ^ toBB;

        pieceBB[piece] ^= fromToBB;
        pieceBB[piece & Piece.colourMask] ^= fromToBB;

        if (move.IsCapture()) {
            if (move.IsFlag(Move.EnPassantCaptureFlag)) {
                int epPawnIdx = Piece.IsColour(piece, Piece.White) ? move.GetTo() - 8 : move.GetTo() + 8;
                ulong epPawnBB = (ulong)1 << epPawnIdx;
                pieceBB[cpiece] ^= epPawnBB;
                pieceBB[cpiece & Piece.colourMask] ^= epPawnBB;
                occupiedBB ^= epPawnBB | toBB;
                emptyBB ^= epPawnBB | toBB;
            } else {
                pieceBB[cpiece] ^= toBB;
                pieceBB[cpiece & Piece.colourMask] ^= toBB;
            }
            occupiedBB ^= fromBB;
            emptyBB ^= fromBB;
        } else {
            occupiedBB ^= fromToBB;
            emptyBB ^= fromToBB;
        }

        AttackedSquareBB[Piece.IsColour(piece, Piece.White) ? 0 : 1] &= ~pieceBB[piece & Piece.colourMask];

    }

    void UnmakeMove(Move move) {

    }

    public BitBoard Copy() {
        ulong[] newPieceBB = new ulong[15];
        Array.Copy(pieceBB, newPieceBB, pieceBB.Length);
        ulong newOccupiedBB = occupiedBB;
        ulong newEmptyBB = emptyBB;
        ulong[] newAttackedSquareBB = new ulong[2];
        Array.Copy(AttackedSquareBB, newAttackedSquareBB, AttackedSquareBB.Length);
        return new BitBoard(newPieceBB, newOccupiedBB, newEmptyBB, newAttackedSquareBB);
    }

}
