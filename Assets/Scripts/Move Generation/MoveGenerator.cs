using System.Collections.Generic;
using UnityEngine;

public class MoveGenerator {

    Board board;
    public List<Move> moves;
    bool whiteToMove;
    BitBoardHelper bitBoardHelper = new();

    public MoveGenerator(Board board) {
        this.board = board;
        moves = new List<Move>();
        whiteToMove = board.whiteToMove;

        GenerateMoves();
    }

    public List<Move> GenerateMoves() {
        //Debug.Log("Generating moves");
        moves.Clear();
        whiteToMove = board.whiteToMove;
        board.bitBoard.AttackedSquareBB[whiteToMove ? 0 : 1] = 0;
        GeneratePawnMoves();
        GenerateKingMoves();
        GenerateKnightMoves();
        return moves;
    }

    ulong WhitePawnsAbleToPush(ulong emptyBB) {
        return bitBoardHelper.ShiftSouth(emptyBB) & board.bitBoard.pieceBB[Piece.WhitePawn];
    }

    ulong WhitePawnsAbleToDoublePush() {
        ulong rank4 = 0x00000000ff000000;
        ulong emptyRank3 = bitBoardHelper.ShiftSouth(board.bitBoard.emptyBB & rank4) & board.bitBoard.emptyBB;
        return WhitePawnsAbleToPush(emptyRank3);
    }

    ulong BlackPawnsAbleToPush(ulong emptyBB) {
        return bitBoardHelper.ShiftNorth(emptyBB) & board.bitBoard.pieceBB[Piece.BlackPawn];
    }

    ulong BlackPawnsAbleToDoublePush() {
        ulong rank5 = 0x000000ff00000000;
        ulong emptyRank6 = bitBoardHelper.ShiftNorth(board.bitBoard.emptyBB & rank5) & board.bitBoard.emptyBB;
        return BlackPawnsAbleToPush(emptyRank6);
    }

    void GeneratePawnMoves() {
        ulong pawnsBB, pushBB, doublePushBB;
        int promotionRank, enPassantRank;
        ulong[] attacksBB;
        int from, to;

        if (whiteToMove) {
            pawnsBB = board.bitBoard.pieceBB[Piece.WhitePawn];
            pushBB = WhitePawnsAbleToPush(board.bitBoard.emptyBB);
            doublePushBB = WhitePawnsAbleToDoublePush();
            attacksBB = board.calcMoveArrays.pawnAttacksBB[0];
            promotionRank = 7;
            enPassantRank = 4;
        } else {
            pawnsBB = board.bitBoard.pieceBB[Piece.BlackPawn];
            pushBB = BlackPawnsAbleToPush(board.bitBoard.emptyBB);
            doublePushBB = BlackPawnsAbleToDoublePush();
            attacksBB = board.calcMoveArrays.pawnAttacksBB[1];
            promotionRank = 0;
            enPassantRank = 3;
        }
        if (pawnsBB == 0) return;

        int searches = 0;
        //Single Pushes
        while (pushBB != 0) {
            searches++;
            from = TrailingZeroCount(pushBB);
            to = whiteToMove ? from + 8 : from - 8;
            Move move = new();
            move.SetFrom(from);
            move.SetTo(to);
            if (Coordinate.RankFromIndex(to) == promotionRank) {
                move.SetFlag(Move.QueenPromotionFlag);
                moves.Add(move);
                move.SetFlag(Move.RookPromotionFlag);
                moves.Add(move);
                move.SetFlag(Move.BishopPromotionFlag);
                moves.Add(move);
                move.SetFlag(Move.KnightPromotionFlag);
                moves.Add(move);
            } else {
                moves.Add(move);
            }
            pushBB &= pushBB - 1;
        }
        //Debug.Log("Pawn single push searches: " + searches);
        searches = 0;
        //Double Pushes
        while (doublePushBB != 0) {
            searches++;
            from = TrailingZeroCount(doublePushBB);
            to = whiteToMove ? from + 16 : from - 16;
            Move move = new();
            move.SetFrom(from);
            move.SetTo(to);
            move.SetFlag(Move.DoublePawnPushFlag);
            moves.Add(move);
            doublePushBB &= doublePushBB - 1;
        }
        //Debug.Log("Pawn double push searches: " + searches);
        searches = 0;
        //Captures
        ulong opponentBB = whiteToMove ? board.bitBoard.pieceBB[Piece.Black] : board.bitBoard.pieceBB[Piece.White];
        int enPassantFile = (int)((board.currentState & Board.enPassantFileMask) >> 4) - 1;
        while (pawnsBB != 0) {
            from = TrailingZeroCount(pawnsBB);
            ulong attacks = attacksBB[from] & opponentBB;
            board.bitBoard.AttackedSquareBB[whiteToMove ? 0 : 1] |= attacksBB[from] & ~board.bitBoard.pieceBB[whiteToMove ? Piece.White : Piece.Black];

            ulong enPassantBB = attacksBB[from] & bitBoardHelper.CalculateEnPassantBB(enPassantFile, whiteToMove);
            if (enPassantBB != 0) {
                Debug.Log("En Passant BB: " + Coordinate.SquareNameFromIndex(TrailingZeroCount(enPassantBB)) + " from " + Coordinate.SquareNameFromIndex(from));
            }
            if (enPassantBB != 0 && Coordinate.RankFromIndex(from) == enPassantRank) {
                Debug.Log("Adding en passant move");
                searches++;
                to = TrailingZeroCount(enPassantBB);
                Move move = new();
                move.SetFrom(from);
                move.SetTo(to);
                move.SetFlag(Move.EnPassantCaptureFlag);
                moves.Add(move);
                board.bitBoard.AttackedSquareBB[whiteToMove ? 0 : 1] |= enPassantBB;
            }

            while (attacks != 0) {
                searches++;
                to = TrailingZeroCount(attacks);
                Move move = new();
                move.SetFrom(from);
                move.SetTo(to);
                move.SetFlag(Move.CapturesFlag);
                if (Coordinate.RankFromIndex(to) == promotionRank) {
                    move.SetFlag(Move.QueenPromotionCaptureFlag);
                    moves.Add(move);
                    move.SetFlag(Move.RookPromotionCaptureFlag);
                    moves.Add(move);
                    move.SetFlag(Move.BishopPromotionCaptureFlag);
                    moves.Add(move);
                    move.SetFlag(Move.KnightPromotionCaptureFlag);
                    moves.Add(move);
                } else {
                    moves.Add(move);
                }
                attacks &= attacks - 1;
            }
            pawnsBB &= pawnsBB - 1;
        }
        //Debug.Log("Pawn capture searches: " + searches);
    }

    void GenerateKingMoves() {
        ulong kingBB = board.bitBoard.pieceBB[whiteToMove ? Piece.WhiteKing : Piece.BlackKing];
        if (kingBB == 0) return;
        int from = TrailingZeroCount(kingBB);
        ulong movesBB = kingBB & ~board.bitBoard.pieceBB[whiteToMove ? Piece.White : Piece.Black];
        board.bitBoard.AttackedSquareBB[whiteToMove ? 0 : 1] |= board.calcMoveArrays.kingMovesBB[from] & ~board.bitBoard.pieceBB[whiteToMove ? Piece.White : Piece.Black];
        while (movesBB != 0) {
            int to = TrailingZeroCount(movesBB);
            Move move = new();
            move.SetFrom(from);
            move.SetTo(to);
            if ((board.bitBoard.pieceBB[whiteToMove ? Piece.Black : Piece.White] & (ulong)0b1 << to) != 0) {
                move.SetFlag(Move.CapturesFlag);
            }
            moves.Add(move);
            movesBB &= movesBB - 1;
        }
    }

    void GenerateKnightMoves() {
        ulong knightBB = board.bitBoard.pieceBB[whiteToMove ? Piece.WhiteKnight : Piece.BlackKnight];
        if (knightBB == 0) return;

        while (knightBB != 0) {
            int from = TrailingZeroCount(knightBB);
            ulong movesBB = board.calcMoveArrays.knightMovesBB[from] & ~board.bitBoard.pieceBB[whiteToMove ? Piece.White : Piece.Black];

            board.bitBoard.AttackedSquareBB[whiteToMove ? 0 : 1] |= board.calcMoveArrays.knightMovesBB[from] & ~board.bitBoard.pieceBB[whiteToMove ? Piece.White : Piece.Black];

            while (movesBB != 0) {
                int to = TrailingZeroCount(movesBB);
                Move move = new();
                move.SetFrom(from);
                move.SetTo(to);
                if ((board.bitBoard.pieceBB[whiteToMove ? Piece.Black : Piece.White] & (ulong)0b1 << to) != 0) {
                    move.SetFlag(Move.CapturesFlag);
                }
                moves.Add(move);
                movesBB &= movesBB - 1;
            }
            knightBB &= knightBB - 1;
        }
    }

    public static int TrailingZeroCount(ulong value) {
        if (value == 0) return 64;
        int count = 0;
        while ((value & 1) == 0) {
            value >>= 1;
            count++;
        }
        return count;
    }
}
