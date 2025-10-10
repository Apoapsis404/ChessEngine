using System.Collections.Generic;
using UnityEngine;

public class MoveGenerator {

    Board board;
    public List<Move> moves;
    bool whiteToMove;
    BitBoardHelper bitBoardHelper = new();
    CalculateMoveArrays calcMoveArrays;
    ulong[] pieceBB;

    ulong checkingPieces;
    public bool[] check = new bool[2];
    ulong pins;

    public MoveGenerator(Board board) {
        this.board = board;
        calcMoveArrays = board.calcMoveArrays;
        moves = new List<Move>();
    }

    public List<Move> GenerateMoves() {
        Debug.Log("Generating moves");
        moves.Clear();

        if (board.GetHalfMoveClock(board.currentState) >= 100) {
            Debug.Log("50 move rule reached");
            return moves;
        }

        whiteToMove = board.whiteToMove;
        board.bitBoard.AttackedSquareBB[whiteToMove ? 0 : 1] = 0;
        pieceBB = board.bitBoard.pieceBB;
        checkingPieces = ulong.MaxValue;

        check[0] = false;
        check[1] = false;

        pins = GetPinBB(whiteToMove ? board.kingSquare[0] : board.kingSquare[1]);
        Debug.Log("Pins: " + pins.ToString("X16"));

        if ((AttacksTo(0UL, board.kingSquare[whiteToMove ? 0 : 1]) & pieceBB[whiteToMove ? Piece.Black : Piece.White]) != 0) {
            check[whiteToMove ? 0 : 1] = true;
            checkingPieces = 0;
            checkingPieces = HandleCheck();
            Debug.Log("IT IS CHECK");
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
        //cpieces |= attacks;

        attacks &= attacks - 1;
        //If there are remaining attacks it is a double check and only king moves are allowed
        if (attacks != 0) {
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

    ulong GetPinBB(int kingSquare = -1) {
        ulong occ = board.bitBoard.occupiedBB;
        ulong enemyPieces = pieceBB[whiteToMove ? Piece.White : Piece.Black];
        ulong pinBB = 0UL;
        pinBB |= GetRookPins(pieceBB[whiteToMove ? Piece.BlackRook : Piece.WhiteRook], occ, enemyPieces, kingSquare);
        pinBB |= GetBishopPins(pieceBB[whiteToMove ? Piece.BlackBishop : Piece.WhiteBishop], occ, enemyPieces, kingSquare);
        pinBB |= GetQueenPins(pieceBB[whiteToMove ? Piece.BlackQueen : Piece.WhiteQueen], occ, enemyPieces, kingSquare);
        return pinBB;
    }

    ulong GetBishopPins(ulong bishopBB, ulong occ, ulong enemyPieces, int kingSquare) {
        ulong pinBB = 0UL;
        ulong kingBetween = 0UL;
        while (bishopBB != 0) {
            int from = TrailingZeroCount(bishopBB);
            ulong newPin = XrayBishopAttacks(occ, enemyPieces, from);
            pinBB |= newPin;
            if (kingSquare != -1 && newPin != 0 && (newPin & (1UL << kingSquare)) != 0) {
                kingBetween |= calcMoveArrays.GetInBetweenInclusive(from, kingSquare);
            }
            bishopBB &= bishopBB - 1;
        }
        if (kingSquare == -1) {
            return pinBB;
        }
        return (pinBB & kingBetween) | kingBetween;
    }

    ulong GetRookPins(ulong rookBB, ulong occ, ulong enemyPieces, int kingSquare) {
        ulong pinBB = 0UL;
        ulong kingBetween = 0UL;
        while (rookBB != 0) {
            int from = TrailingZeroCount(rookBB);
            ulong newPin = XrayRookAttacks(occ, enemyPieces, from);
            pinBB |= newPin;
            if (kingSquare != -1 && newPin != 0 && (newPin & (1UL << kingSquare)) != 0) {
                kingBetween |= calcMoveArrays.GetInBetweenInclusive(from, kingSquare);
            }
            rookBB &= rookBB - 1;
        }
        if (kingSquare == -1) {
            return pinBB;
        }
        return (pinBB & kingBetween) | kingBetween;
    }

    ulong GetQueenPins(ulong queenBB, ulong occ, ulong enemyPieces, int kingSquare) {
        ulong pinBB = 0UL;
        ulong kingBetween = 0UL;
        while (queenBB != 0) {
            int from = TrailingZeroCount(queenBB);
            ulong newPin = XrayRookAttacks(occ, enemyPieces, from);
            newPin |= XrayBishopAttacks(occ, enemyPieces, from);
            pinBB |= newPin;
            if (kingSquare != -1 && newPin != 0 && (newPin & (1UL << kingSquare)) != 0) {
                Debug.Log("new pin: " + newPin.ToString("X16"));
                kingBetween |= calcMoveArrays.GetInBetweenInclusive(from, kingSquare);
            }
            queenBB &= queenBB - 1;
        }
        if (kingSquare == -1) {
            return pinBB;
        }
        return (pinBB & kingBetween) | kingBetween;
    }

    ulong Pinned(int kingSquare, int from) {
        ulong lines = (Coordinate.RankFromIndex(from) == Coordinate.RankFromIndex(kingSquare)) ||
                      (Coordinate.FileFromIndex(from) == Coordinate.FileFromIndex(kingSquare)) ?
            GetRookMovesFromSquare(kingSquare, 0UL) & GetRookMovesFromSquare(from, 0UL) :
            GetBishopMovesFromSquare(kingSquare, 0UL) & GetBishopMovesFromSquare(from, 0UL);
        return lines;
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

        //Single Pushes
        SinglePush(pushBB, promotionRank);

        //Double Pushes
        DoublePush(doublePushBB);

        //Captures
        ulong opponentBB = whiteToMove ? pieceBB[Piece.Black] : pieceBB[Piece.White];
        int enPassantFile = (int)((board.currentState & Board.enPassantFileMask) >> 4) - 1;
        Captures(pawnsBB, attacksBB, opponentBB, promotionRank, enPassantRank, enPassantFile);
    }

    void SinglePush(ulong pushBB, int promotionRank) {
        int from, to;
        while (pushBB != 0) {
            from = TrailingZeroCount(pushBB);
            to = whiteToMove ? from + 8 : from - 8;
            if (check[whiteToMove ? 0 : 1] && ((1UL << to) & checkingPieces) == 0) {
                pushBB &= pushBB - 1;
                continue;
            }

            if ((pins & (1UL << from)) != 0 && ((Pinned(whiteToMove ? board.kingSquare[0] : board.kingSquare[1], from) & (1UL << to)) == 0)) {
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
    }

    void DoublePush(ulong doublePushBB) {
        int from, to;
        while (doublePushBB != 0) {
            from = TrailingZeroCount(doublePushBB);
            to = whiteToMove ? from + 16 : from - 16;
            if (check[whiteToMove ? 0 : 1] && ((1UL << to) & checkingPieces) == 0) {
                doublePushBB &= doublePushBB - 1;
                continue;
            }
            if ((pins & (1UL << from)) != 0 && ((Pinned(whiteToMove ? board.kingSquare[0] : board.kingSquare[1], from) & (1UL << to)) == 0)) {
                doublePushBB &= doublePushBB - 1;
                continue;
            }
            var move = CreateMove(from, to, Move.DoublePawnPushFlag);
            moves.Add(move);
            doublePushBB &= doublePushBB - 1;
        }
    }

    void Captures(ulong pawnsBB, ulong[] attacksBB, ulong opponentBB, int promotionRank, int enPassantRank, int enPassantFile) {
        int from, to;
        while (pawnsBB != 0) {
            from = TrailingZeroCount(pawnsBB);

            ulong attacks = attacksBB[from] & opponentBB;

            ulong enPassantBB = attacksBB[from] & bitBoardHelper.CalculateEnPassantBB(enPassantFile, whiteToMove);
            if (enPassantBB != 0 && Coordinate.RankFromIndex(from) == enPassantRank) {
                HandleEnPassant(from, enPassantRank, enPassantBB);
            }

            if (check[whiteToMove ? 0 : 1]) {
                attacks &= checkingPieces;
            }

            if ((pins & (1UL << from)) != 0) {
                attacks &= Pinned(whiteToMove ? board.kingSquare[0] : board.kingSquare[1], from);
            }

            while (attacks != 0) {
                to = TrailingZeroCount(attacks);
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
        if (!CheckLegal(move, board.Square[to + (whiteToMove ? -8 : 8)])) {
            return;
        }

        moves.Add(move);
    }

    void GenerateKingMoves() {

        int pieceColor = whiteToMove ? Piece.White : Piece.Black;

        ulong friendlyPieces = pieceBB[pieceColor];
        ulong enemyPieces = pieceBB[whiteToMove ? Piece.Black : Piece.White];

        ulong kingBB = pieceBB[pieceColor | Piece.King];
        if (kingBB == 0) return;
        int from = TrailingZeroCount(kingBB);
        ulong movesBB = calcMoveArrays.kingMovesBB[from] & ~friendlyPieces;
        if (check[whiteToMove ? 0 : 1]) {
            Debug.Log("Moves: " + movesBB.ToString("X16"));
            Debug.Log("chekcking pieces: " + checkingPieces.ToString("X16"));
            Debug.Log("GetPinBB: " + (~GetPinBB(-1)).ToString("X16"));
            movesBB ^= checkingPieces & movesBB;
            movesBB &= ~GetPinBB(-1);
        }


        while (movesBB != 0) {
            int to = TrailingZeroCount(movesBB);

            if ((AttacksTo(0UL, to) & enemyPieces) != 0) {
                movesBB &= movesBB - 1;
                continue;
            }

            var move = CreateMove(from, to);
            if ((enemyPieces & (ulong)0b1 << to) != 0) {
                move.SetFlag(Move.CapturesFlag);
            }
            moves.Add(move);
            movesBB &= movesBB - 1;
        }

        //Castling
        if (whiteToMove) {
            if ((board.currentState & Board.castlingRightsMask & 0b1000) != 0) {
                //White king side
                if (CalculateCastleRights(board.bitBoard.occupiedBB, true, true)) {
                    var move = CreateMove(from, 6, Move.KingCasleFlag);
                    moves.Add(move);
                }
            }
            if ((board.currentState & Board.castlingRightsMask & 0b0100) != 0) {
                //White queen side
                if (CalculateCastleRights(board.bitBoard.occupiedBB, true, false)) {
                    var move = CreateMove(from, 2, Move.QueenCasleFlag);
                    moves.Add(move);
                }
            }
        } else {
            if ((board.currentState & Board.castlingRightsMask & 0b0010) != 0) {
                //Black king side
                if (CalculateCastleRights(board.bitBoard.occupiedBB, false, true)) {
                    var move = CreateMove(from, 62, Move.KingCasleFlag);
                    moves.Add(move);
                }
            }
            if ((board.currentState & Board.castlingRightsMask & 0b0001) != 0) {
                //Black queen side
                if (CalculateCastleRights(board.bitBoard.occupiedBB, false, false)) {
                    var move = CreateMove(from, 58, Move.QueenCasleFlag);
                    moves.Add(move);
                }
            }
        }
    }

    void GenerateKnightMoves() {
        ulong knightBB = pieceBB[whiteToMove ? Piece.WhiteKnight : Piece.BlackKnight];
        ulong friendlyPieces = pieceBB[whiteToMove ? Piece.White : Piece.Black];
        ulong enemyPieces = pieceBB[whiteToMove ? Piece.Black : Piece.White];
        if (knightBB == 0) return;

        while (knightBB != 0) {
            int from = TrailingZeroCount(knightBB);
            ulong movesBB = board.calcMoveArrays.knightMovesBB[from] & ~friendlyPieces;
            if (check[whiteToMove ? 0 : 1]) {
                movesBB &= checkingPieces;
            }

            if ((pins & 1UL << from) != 0) {
                Debug.Log("Knight at square: " + Coordinate.SquareNameFromIndex(from) + "is pinned");
                movesBB = 0UL;
            }

            while (movesBB != 0) {
                int to = TrailingZeroCount(movesBB);
                var move = CreateMove(from, to);
                if ((enemyPieces & 1UL << to) != 0) {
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
        ulong friendlyPieces = pieceBB[whiteToMove ? Piece.White : Piece.Black];
        ulong enemyPieces = pieceBB[whiteToMove ? Piece.Black : Piece.White];

        if (rookBB == 0) return;
        while (rookBB != 0) {
            int from = TrailingZeroCount(rookBB);
            ulong movesBB = GetRookMovesFromSquare(from) & ~friendlyPieces;
            if (check[whiteToMove ? 0 : 1]) {
                movesBB &= checkingPieces;
            }

            if ((pins & 1UL << from) != 0) {
                Debug.Log("Rook at square: " + Coordinate.SquareNameFromIndex(from) + "is pinned");
                movesBB &= Pinned(board.kingSquare[whiteToMove ? 0 : 1], from);
            }

            while (movesBB != 0) {
                int to = TrailingZeroCount(movesBB);
                var move = CreateMove(from, to);
                if ((enemyPieces & 1UL << to) != 0) {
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
        ulong bishopBB = pieceBB[whiteToMove ? Piece.WhiteBishop : Piece.BlackBishop];
        ulong friendlyPieces = pieceBB[whiteToMove ? Piece.White : Piece.Black];
        ulong enemyPieces = pieceBB[whiteToMove ? Piece.Black : Piece.White];

        if (bishopBB == 0) return;
        while (bishopBB != 0) {
            int from = TrailingZeroCount(bishopBB);
            ulong movesBB = GetBishopMovesFromSquare(from) & ~friendlyPieces;
            if (check[whiteToMove ? 0 : 1]) {
                movesBB &= checkingPieces;
            }

            if ((pins & 1UL << from) != 0) {
                Debug.Log("Bishop at square: " + Coordinate.SquareNameFromIndex(from) + "is pinned");
                movesBB &= Pinned(board.kingSquare[whiteToMove ? 0 : 1], from);
            }

            while (movesBB != 0) {
                int to = TrailingZeroCount(movesBB);
                var move = CreateMove(from, to);
                if ((enemyPieces & (ulong)0b1 << to) != 0) {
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
        ulong friendlyPieces = pieceBB[whiteToMove ? Piece.White : Piece.Black];
        ulong enemyPieces = pieceBB[whiteToMove ? Piece.Black : Piece.White];

        if (queenBB == 0) return;
        while (queenBB != 0) {
            int from = TrailingZeroCount(queenBB);
            ulong movesBB = (GetRookMovesFromSquare(from) | GetBishopMovesFromSquare(from)) & ~friendlyPieces;
            movesBB &= checkingPieces;

            if ((pins & 1UL << from) != 0) {
                Debug.Log("Queen at square: " + Coordinate.SquareNameFromIndex(from) + "is pinned");
                Debug.Log("Queen moves before pin: " + movesBB.ToString("X16"));
                movesBB &= Pinned(board.kingSquare[whiteToMove ? 0 : 1], from);
                Debug.Log("Queen moves after pin: " + movesBB.ToString("X16"));
            }

            while (movesBB != 0) {
                int to = TrailingZeroCount(movesBB);
                var move = CreateMove(from, to);
                if ((enemyPieces & 1UL << to) != 0) {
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

    public ulong AttacksTo(ulong occ, int square, ulong[] pieceBB) {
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
            | (GetBishopMovesFromSquare(square, occ) & bishopsQueens)
            | (GetRookMovesFromSquare(square, occ) & rooksQueens);
    }

    public bool CalculateCastleRights(ulong occ, bool whiteToMove, bool kingSide) {
        if (check[whiteToMove ? 0 : 1]) return false;
        bool attacked = false;
        if (whiteToMove) {
            if (kingSide) {
                attacked = (AttacksTo(occ, 5) | AttacksTo(occ, 6) | AttacksTo(occ, 7)) != 0;
                return (occ & BitBoardHelper.whiteKingSideEmptyMask) == 0 && !attacked;
            } else {
                attacked = (AttacksTo(occ, 0) | AttacksTo(occ, 1) | AttacksTo(occ, 2) | AttacksTo(occ, 3)) != 0;
                return (occ & BitBoardHelper.whiteQueenSideEmptyMask) == 0 && !attacked;
            }
        } else {
            if (kingSide) {
                attacked = (AttacksTo(occ, 61) | AttacksTo(occ, 62) | AttacksTo(occ, 63)) != 0;
                return (occ & BitBoardHelper.blackKingSideEmptyMask) == 0 && !attacked;
            } else {
                attacked = (AttacksTo(occ, 56) | AttacksTo(occ, 57) | AttacksTo(occ, 58) | AttacksTo(occ, 59)) != 0;
                return (occ & BitBoardHelper.blackQueenSideEmptyMask) == 0 && !attacked;
            }
        }
    }

    bool CheckLegal(Move move, int cpiece = 0) {
        int piece = board.Square[move.GetFrom()];
        BitBoard newBoard = board.bitBoard.Copy();
        newBoard.MakeMove(move, piece, cpiece);
        int kingSquare = TrailingZeroCount(newBoard.pieceBB[whiteToMove ? Piece.WhiteKing : Piece.BlackKing]);
        ulong attacks = AttacksTo(newBoard.occupiedBB, kingSquare, newBoard.pieceBB);
        return (attacks & newBoard.pieceBB[whiteToMove ? Piece.Black : Piece.White]) == 0;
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
