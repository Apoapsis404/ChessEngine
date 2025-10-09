using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class MoveGenerator {

    Board board;
    public List<Move> moves;
    bool whiteToMove;
    BitBoardHelper bitBoardHelper = new();
    CalculateMoveArrays calcMoveArrays;
    ulong[] pieceBB;

    ulong checkingPieces;
    public bool[] check = new bool[2];
    bool doubleCheck;

    public MoveGenerator(Board board) {
        this.board = board;
        calcMoveArrays = board.calcMoveArrays;
        moves = new List<Move>();
    }

    public List<Move> GenerateMoves() {
        //Debug.Log("Generating moves");
        moves.Clear();
        whiteToMove = board.whiteToMove;
        board.bitBoard.AttackedSquareBB[whiteToMove ? 0 : 1] = 0;
        pieceBB = board.bitBoard.pieceBB;
        checkingPieces = ulong.MaxValue;

        check[0] = false;
        check[1] = false;
        doubleCheck = false;

        if ((AttacksTo(0UL, board.kingSquare[whiteToMove ? 0 : 1]) & pieceBB[whiteToMove ? Piece.Black : Piece.White]) != 0) {
            check[whiteToMove ? 0 : 1] = true;
            checkingPieces = 0;
            checkingPieces = HandleCheck();
            Debug.Log("IT IS CHECK");
            Debug.Log("Checking Pieces: " + checkingPieces.ToString("X16"));
        }
        GeneratePawnMoves();
        GenerateKingMoves();
        GenerateKnightMoves();
        GenerateRookMoves();
        GenerateBishopMoves();
        GenerateQueenMoves();
        return moves;
    }

    //Handle Check
    ulong HandleCheck() {
        //return (AttacksTo(board.bitBoard.occupiedBB, board.kingSquare[whiteToMove ? 0 : 1]) & pieceBB[whiteToMove ? 1 : 0]);
        ulong cpieces = 0;
        int kSquare = board.kingSquare[whiteToMove ? 0 : 1];
        ulong attacks = AttacksTo(board.bitBoard.occupiedBB, kSquare) & pieceBB[whiteToMove ? Piece.Black : Piece.White];
        //Debug.Log("Attacks to king: " + attacks.ToString("X16"));
        int attackFromSquare = TrailingZeroCount(attacks);

        Debug.Log("King square: " + kSquare.ToString() + " Attack Square: " + attackFromSquare.ToString());

        cpieces |= calcMoveArrays.triangleInBetween[calcMoveArrays.TriangularIndex(kSquare, attackFromSquare)];
        cpieces |= attacks;

        attacks &= attacks - 1;
        //Debug.Log("Attacks after finding first: " + attacks.ToString("X16"));

        //If there are remaining attacks it is a double check and only king moves are allowed
        if (attacks != 0) {
            Debug.Log("Double Check");
            doubleCheck = true;
            return 0UL;
        }

        return cpieces;
    }

    //Handle pins

    ulong XrayRookAttacks(ulong occ, ulong blockers, int square) {
        ulong attacks = GetRookMovesFromSquare(square, occ);
        blockers &= attacks;
        return attacks ^ GetRookMovesFromSquare(square, occ ^ blockers);
    }

    ulong XrayBishopAttacks(ulong occ, ulong blockers, int square) {
        ulong attacks = GetBishopMovesFromSquare(square, occ);
        blockers &= attacks;
        return attacks ^ GetBishopMovesFromSquare(square, occ ^ blockers);
    }



    ulong WhitePawnsAbleToPush(ulong emptyBB) {
        return bitBoardHelper.ShiftSouth(emptyBB) & pieceBB[Piece.WhitePawn];
    }

    ulong WhitePawnsAbleToDoublePush() {
        ulong rank4 = 0x00000000ff000000;
        ulong emptyRank3 = bitBoardHelper.ShiftSouth(board.bitBoard.emptyBB & rank4) & board.bitBoard.emptyBB;
        return WhitePawnsAbleToPush(emptyRank3);
    }

    ulong BlackPawnsAbleToPush(ulong emptyBB) {
        return bitBoardHelper.ShiftNorth(emptyBB) & pieceBB[Piece.BlackPawn];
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
            pawnsBB = pieceBB[Piece.WhitePawn];
            pushBB = WhitePawnsAbleToPush(board.bitBoard.emptyBB);
            doublePushBB = WhitePawnsAbleToDoublePush();
            attacksBB = calcMoveArrays.pawnAttacksBB[0];
            promotionRank = 7;
            enPassantRank = 4;
        } else {
            pawnsBB = pieceBB[Piece.BlackPawn];
            pushBB = BlackPawnsAbleToPush(board.bitBoard.emptyBB);
            doublePushBB = BlackPawnsAbleToDoublePush();
            attacksBB = calcMoveArrays.pawnAttacksBB[1];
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
            if (check[whiteToMove ? 0 : 1] && ((1UL << to) & checkingPieces) == 0) {
                pushBB &= pushBB - 1;
                continue;
            }
            var move = CreateMove(from, to);
            if (Coordinate.RankFromIndex(to) == promotionRank) {
                Debug.Log("Adding promotion move from: " + Coordinate.SquareNameFromIndex(from) + " to: " + Coordinate.SquareNameFromIndex(to));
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
            if (check[whiteToMove ? 0 : 1] && ((1UL << to) & checkingPieces) == 0) {
                doublePushBB &= doublePushBB - 1;
                continue;
            }
            var move = CreateMove(from, to, Move.DoublePawnPushFlag);
            moves.Add(move);
            doublePushBB &= doublePushBB - 1;
        }
        //Debug.Log("Pawn double push searches: " + searches);
        searches = 0;
        //Captures
        ulong opponentBB = whiteToMove ? pieceBB[Piece.Black] : pieceBB[Piece.White];
        int enPassantFile = (int)((board.currentState & Board.enPassantFileMask) >> 4) - 1;
        while (pawnsBB != 0) {
            from = TrailingZeroCount(pawnsBB);

            ulong attacks = attacksBB[from] & opponentBB;
            board.bitBoard.AttackedSquareBB[whiteToMove ? 0 : 1] |= attacksBB[from] & ~pieceBB[whiteToMove ? Piece.White : Piece.Black];

            ulong enPassantBB = attacksBB[from] & bitBoardHelper.CalculateEnPassantBB(enPassantFile, whiteToMove);
            if (enPassantBB != 0 && Coordinate.RankFromIndex(from) == enPassantRank) {
                HandleEnPassant(from, enPassantRank, enPassantBB);
            }

            if (check[whiteToMove ? 0 : 1]) {
                attacks &= checkingPieces;
            }

            while (attacks != 0) {
                searches++;
                to = TrailingZeroCount(attacks);
                /* if (check[whiteToMove ? 0 : 1] && (1UL << to & checkingPieces) == 0) {
                    attacks &= attacks - 1;
                    continue;
                } */
                var move = CreateMove(from, to, Move.CapturesFlag);
                if (Coordinate.RankFromIndex(to) == promotionRank) {
                    Debug.Log("Adding promotion captures move from: " + Coordinate.SquareNameFromIndex(from) + " to: " + Coordinate.SquareNameFromIndex(to));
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

    void HandleEnPassant(int from, int enPassantRank, ulong enPassantBB) {
        //Debug.Log("Adding en passant move");
        int to = 0;
        if (check[whiteToMove ? 0 : 1]) {
            ulong attacksToKing = AttacksTo(board.bitBoard.occupiedBB, board.kingSquare[whiteToMove ? 0 : 1]);
            int idx = Coordinate.IndexFromFileAndRank(Coordinate.FileFromIndex(from), enPassantRank);
            if (((1UL << idx) & attacksToKing) == 0) {
                return;
            }
        }


        to = TrailingZeroCount(enPassantBB);
        var move = CreateMove(from, to, Move.EnPassantCaptureFlag);
        moves.Add(move);

        board.bitBoard.AttackedSquareBB[whiteToMove ? 0 : 1] |= enPassantBB;
    }

    void GenerateKingMoves() {

        int pieceColor = whiteToMove ? Piece.White : Piece.Black;

        ulong kingBB = pieceBB[pieceColor | Piece.King];
        if (kingBB == 0) return;
        int from = TrailingZeroCount(kingBB);
        ulong movesBB = calcMoveArrays.kingMovesBB[from] & ~pieceBB[pieceColor];
        if (check[whiteToMove ? 0 : 1]) {
            if (doubleCheck) {
                movesBB ^= checkingPieces;
            } else {
                movesBB &= checkingPieces;
            }
        }

        Debug.Log("King moves bitboard: " + movesBB.ToString("X16"));


        board.bitBoard.AttackedSquareBB[whiteToMove ? 0 : 1] |= board.calcMoveArrays.kingMovesBB[from] & ~pieceBB[whiteToMove ? Piece.White : Piece.Black];
        while (movesBB != 0) {
            int to = TrailingZeroCount(movesBB);

            if ((AttacksTo(0UL, to) & pieceBB[whiteToMove ? Piece.Black : Piece.White]) != 0) {
                Debug.Log("Square attacked: " + Coordinate.SquareNameFromIndex(to));
                movesBB &= movesBB - 1;
                continue;
            }

            var move = CreateMove(from, to);
            if ((pieceBB[whiteToMove ? Piece.Black : Piece.White] & (ulong)0b1 << to) != 0) {
                move.SetFlag(Move.CapturesFlag);
            }
            moves.Add(move);
            movesBB &= movesBB - 1;
        }

        //Castling
        if (whiteToMove) {
            if ((board.currentState & Board.castlingRightsMask & 0b1000) != 0) {
                //White king side
                if (bitBoardHelper.CalculateCastleRights(board.bitBoard.emptyBB, board.bitBoard.AttackedSquareBB[1], true, true)) {
                    var move = CreateMove(from, 6, Move.KingCasleFlag);
                    moves.Add(move);
                }
            }
            if ((board.currentState & Board.castlingRightsMask & 0b0100) != 0) {
                //White queen side
                if (bitBoardHelper.CalculateCastleRights(board.bitBoard.emptyBB, board.bitBoard.AttackedSquareBB[1], true, false)) {
                    var move = CreateMove(from, 2, Move.QueenCasleFlag);
                    moves.Add(move);
                }
            }
        } else {
            if ((board.currentState & Board.castlingRightsMask & 0b0010) != 0) {
                //Black king side
                if (bitBoardHelper.CalculateCastleRights(board.bitBoard.emptyBB, board.bitBoard.AttackedSquareBB[0], false, true)) {
                    var move = CreateMove(from, 62, Move.KingCasleFlag);
                    moves.Add(move);
                }
            }
            if ((board.currentState & Board.castlingRightsMask & 0b0001) != 0) {
                //Black queen side
                if (bitBoardHelper.CalculateCastleRights(board.bitBoard.emptyBB, board.bitBoard.AttackedSquareBB[0], false, false)) {
                    var move = CreateMove(from, 58, Move.QueenCasleFlag);
                    moves.Add(move);
                }
            }
        }
    }

    void GenerateKnightMoves() {
        ulong knightBB = pieceBB[whiteToMove ? Piece.WhiteKnight : Piece.BlackKnight];
        if (knightBB == 0) return;

        while (knightBB != 0) {
            int from = TrailingZeroCount(knightBB);
            ulong movesBB = board.calcMoveArrays.knightMovesBB[from] & ~pieceBB[whiteToMove ? Piece.White : Piece.Black];
            if (check[whiteToMove ? 0 : 1]) {
                movesBB &= checkingPieces;
            }

            board.bitBoard.AttackedSquareBB[whiteToMove ? 0 : 1] |= board.calcMoveArrays.knightMovesBB[from] & ~pieceBB[whiteToMove ? Piece.White : Piece.Black];

            while (movesBB != 0) {
                int to = TrailingZeroCount(movesBB);
                var move = CreateMove(from, to);
                if ((pieceBB[whiteToMove ? Piece.Black : Piece.White] & (ulong)0b1 << to) != 0) {
                    move.SetFlag(Move.CapturesFlag);
                }
                moves.Add(move);
                movesBB &= movesBB - 1;
            }
            knightBB &= knightBB - 1;
        }
    }

    void GenerateRookMoves() {
        // Rooks
        ulong rookBB = pieceBB[whiteToMove ? Piece.WhiteRook : Piece.BlackRook];
        if (rookBB == 0) return;
        while (rookBB != 0) {
            int from = TrailingZeroCount(rookBB);
            ulong movesBB = GetRookMovesFromSquare(from) & ~pieceBB[whiteToMove ? Piece.White : Piece.Black];
            if (check[whiteToMove ? 0 : 1]) {
                movesBB &= checkingPieces;
            }

            board.bitBoard.AttackedSquareBB[whiteToMove ? 0 : 1] |= movesBB;

            while (movesBB != 0) {
                int to = TrailingZeroCount(movesBB);
                var move = CreateMove(from, to);
                if ((pieceBB[whiteToMove ? Piece.Black : Piece.White] & (ulong)0b1 << to) != 0) {
                    move.SetFlag(Move.CapturesFlag);
                }
                moves.Add(move);
                movesBB &= movesBB - 1;
            }
            rookBB &= rookBB - 1;
        }
    }

    ulong GetRookMovesFromSquare(int square) {
        MagicBitboard.MagicEntry magicEntry = calcMoveArrays.magicBitboard.RookMagicsEntries[square];
        ulong occupancy = board.bitBoard.occupiedBB & magicEntry.mask;
        occupancy *= magicEntry.magic;
        occupancy >>= (64 - calcMoveArrays.magicBitboard.RookBits[square]);
        return calcMoveArrays.rookAttacksBB[square][occupancy];
    }

    ulong GetRookMovesFromSquare(int square, ulong occ) {
        MagicBitboard.MagicEntry magicEntry = calcMoveArrays.magicBitboard.RookMagicsEntries[square];
        ulong occupancy = occ & magicEntry.mask;
        occupancy *= magicEntry.magic;
        occupancy >>= (64 - calcMoveArrays.magicBitboard.RookBits[square]);
        return calcMoveArrays.rookAttacksBB[square][occupancy];
    }

    void GenerateBishopMoves() {
        // Bishops
        ulong bishopBB = pieceBB[whiteToMove ? Piece.WhiteBishop : Piece.BlackBishop];
        if (bishopBB == 0) return;
        while (bishopBB != 0) {
            int from = TrailingZeroCount(bishopBB);
            ulong movesBB = GetBishopMovesFromSquare(from) & ~pieceBB[whiteToMove ? Piece.White : Piece.Black];
            if (check[whiteToMove ? 0 : 1]) {
                movesBB &= checkingPieces;
            }

            board.bitBoard.AttackedSquareBB[whiteToMove ? 0 : 1] |= movesBB;

            while (movesBB != 0) {
                int to = TrailingZeroCount(movesBB);
                var move = CreateMove(from, to);
                if ((pieceBB[whiteToMove ? Piece.Black : Piece.White] & (ulong)0b1 << to) != 0) {
                    move.SetFlag(Move.CapturesFlag);
                }
                moves.Add(move);
                movesBB &= movesBB - 1;
            }
            bishopBB &= bishopBB - 1;
        }
    }

    ulong GetBishopMovesFromSquare(int square) {
        MagicBitboard.MagicEntry magicEntry = calcMoveArrays.magicBitboard.BishopMagicsEntries[square];
        ulong occupancy = board.bitBoard.occupiedBB & magicEntry.mask;
        occupancy *= magicEntry.magic;
        occupancy >>= (64 - calcMoveArrays.magicBitboard.BishopBits[square]);
        return calcMoveArrays.bishopAttacksBB[square][occupancy];
    }

    ulong GetBishopMovesFromSquare(int square, ulong occ) {
        MagicBitboard.MagicEntry magicEntry = calcMoveArrays.magicBitboard.BishopMagicsEntries[square];
        ulong occupancy = occ & magicEntry.mask;
        occupancy *= magicEntry.magic;
        occupancy >>= (64 - calcMoveArrays.magicBitboard.BishopBits[square]);
        return calcMoveArrays.bishopAttacksBB[square][occupancy];
    }

    void GenerateQueenMoves() {
        ulong queenBB = pieceBB[whiteToMove ? Piece.WhiteQueen : Piece.BlackQueen];
        if (queenBB == 0) return;
        while (queenBB != 0) {
            int from = TrailingZeroCount(queenBB);
            ulong movesBB = (GetRookMovesFromSquare(from) | GetBishopMovesFromSquare(from)) & ~pieceBB[whiteToMove ? Piece.White : Piece.Black];
            movesBB &= checkingPieces;
            board.bitBoard.AttackedSquareBB[whiteToMove ? 0 : 1] |= movesBB;

            while (movesBB != 0) {
                int to = TrailingZeroCount(movesBB);
                var move = CreateMove(from, to);
                if ((pieceBB[whiteToMove ? Piece.Black : Piece.White] & 1UL << to) != 0) {
                    move.SetFlag(Move.CapturesFlag);
                }
                moves.Add(move);
                movesBB &= movesBB - 1;
            }
            queenBB &= queenBB - 1;
        }
    }

    public ulong AttacksTo(ulong occ, int square) {
        ulong knights, kings, bishopsQueens, rooksQueens;
        knights = pieceBB[Piece.WhiteKnight] | pieceBB[Piece.BlackKnight];
        kings = pieceBB[Piece.WhiteKing] | pieceBB[Piece.BlackKing];
        rooksQueens = pieceBB[Piece.WhiteQueen] | pieceBB[Piece.BlackQueen];
        bishopsQueens = pieceBB[Piece.WhiteQueen] | pieceBB[Piece.BlackQueen];
        rooksQueens |= pieceBB[Piece.WhiteRook] | pieceBB[Piece.BlackRook];
        bishopsQueens |= pieceBB[Piece.WhiteBishop] | pieceBB[Piece.BlackBishop];

        return (calcMoveArrays.pawnAttacksBB[0][square] & pieceBB[Piece.BlackPawn])
            | (calcMoveArrays.pawnAttacksBB[1][square] & pieceBB[Piece.WhitePawn])
            | (calcMoveArrays.knightMovesBB[square] & knights)
            | (calcMoveArrays.kingMovesBB[square] & kings)
            | (GetBishopMovesFromSquare(square) & bishopsQueens)
            | (GetRookMovesFromSquare(square) & rooksQueens);
    }

    bool AttackedByColor(ulong occ, int square, int color) {
        Debug.Log(occ.ToString("X16") + " " + square.ToString() + " " + color.ToString());
        ulong pawns = pieceBB[color | Piece.Pawn];
        if ((calcMoveArrays.pawnAttacksBB[color == Piece.White ? 1 : 0][square] & pawns) != 0) return true;
        ulong knights = pieceBB[color | Piece.Knight];
        if ((calcMoveArrays.knightMovesBB[square] & knights) != 0) return true;
        ulong kings = pieceBB[color | Piece.King];
        if ((calcMoveArrays.kingMovesBB[square] & kings) != 0) return true;
        ulong rooks = pieceBB[color | Piece.Rook];
        if ((calcMoveArrays.rookAttacksBB[square][occ] & rooks) != 0) return true;
        ulong bishops = pieceBB[color | Piece.Bishop];
        if ((calcMoveArrays.bishopAttacksBB[square][occ] & bishops) != 0) return true;
        ulong queens = pieceBB[color | Piece.Queen];
        if ((calcMoveArrays.bishopAttacksBB[square][occ] | calcMoveArrays.rookAttacksBB[square][occ] & queens) != 0) return true;
        return false;
    }

    public Move CreateMove(int from, int to, int flags = 0) {
        Move move = new();
        move.SetFrom(from);
        move.SetTo(to);
        move.SetFlag(flags);
        return move;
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
