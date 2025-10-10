using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assertions;

public class CalculateMoveArrays : MonoBehaviour {

    public ulong[] kingMovesBB = new ulong[64];
    public ulong[] knightMovesBB = new ulong[64];
    public ulong[][] pawnAttacksBB = new ulong[2][]; //0 = white, 1 = black

    // Magic Attack bitboards
    public ulong[][] rookAttacksBB = new ulong[64][];
    public ulong[][] bishopAttacksBB = new ulong[64][];

    public ulong[] triangleInBetween = new ulong[64 * 65 / 2];

    BitBoardHelper bbHelper = new();
    public MagicBitboard magicBitboard;
    SaveCalcs calcs;

    void Start() {
    }

    public void SaveCalcsToFile() {
        magicBitboard = GetComponent<MagicBitboard>();
        calcs = new(this);
        calcs.Save();
    }

    public int ReadInCalcs() {
        magicBitboard = GetComponent<MagicBitboard>();
        calcs = new(this);
        List<ulong[]> loadedBB = calcs.LoadBB();
        if (loadedBB == null) {
            return SaveCalcs.ReadBitboardFail;
        }



        int idx = 0;
        kingMovesBB = loadedBB[idx++];
        knightMovesBB = loadedBB[idx++];
        pawnAttacksBB[0] = loadedBB[idx++];
        pawnAttacksBB[1] = loadedBB[idx++];

        for (int i = 0; i < 64; i++) {
            rookAttacksBB[i] = loadedBB[idx++];
        }
        for (int i = 0; i < 64; i++) {
            bishopAttacksBB[i] = loadedBB[idx++];
        }

        triangleInBetween = loadedBB[idx];

        if (!magicBitboard.ReadEntriesAndMasks(calcs)) {
            return SaveCalcs.ReadMagicFail;
        }

        return 0;

    }

    public void Calculate(bool saveToFile) {

        magicBitboard = GetComponent<MagicBitboard>();
        pawnAttacksBB[0] = new ulong[64];
        pawnAttacksBB[1] = new ulong[64];

        CalculateKingMoves();
        CalculateKnightMoves();
        CalculatePawnAttacks();

        CalculateMagicBitboards();
        CalculateAllBishopAttacks();
        CalculateAllRookAttacks();

        CalculateAllInBetween();

        if (saveToFile) {
            SaveCalcsToFile();
        }
    }

    public void CalculateMagicBitboards() {
        magicBitboard.InitializeMagicBitboards();
    }

    ulong KingAttacks(ulong kingBB) {
        ulong attacks = bbHelper.ShiftEast(kingBB) | bbHelper.ShiftWest(kingBB);
        kingBB |= attacks;
        attacks |= bbHelper.ShiftNorth(kingBB) | bbHelper.ShiftSouth(kingBB);
        return attacks;
    }

    void CalculateKingMoves() {
        for (int i = 0; i < 64; i++) {
            ulong kingBB = (ulong)0b1 << i;
            kingMovesBB[i] = KingAttacks(kingBB);
        }
    }

    ulong KnightAttacks(ulong knightBB) {
        ulong west, east, attacks;
        west = bbHelper.ShiftWest(knightBB);
        east = bbHelper.ShiftEast(knightBB);
        attacks = (east | west) << 16;
        attacks |= (east | west) >> 16;
        west = bbHelper.ShiftWest(west);
        east = bbHelper.ShiftEast(east);
        attacks |= (east | west) << 8;
        attacks |= (east | west) >> 8;
        return attacks;
    }

    void CalculateKnightMoves() {
        for (int i = 0; i < 64; i++) {
            ulong knightBB = (ulong)0b1 << i;
            knightMovesBB[i] = KnightAttacks(knightBB);
        }
    }

    ulong PawnAttacks(ulong pawnBB, int colour) {
        if (colour == Piece.White) {
            return bbHelper.ShiftNortheast(pawnBB) | bbHelper.ShiftNorthwest(pawnBB);
        } else {
            return bbHelper.ShiftSoutheast(pawnBB) | bbHelper.ShiftSouthwest(pawnBB);
        }
    }

    void CalculatePawnAttacks() {
        for (int i = 0; i < 64; i++) {
            ulong pawnBB = (ulong)0b1 << i;
            pawnAttacksBB[0][i] = PawnAttacks(pawnBB, Piece.White);
            pawnAttacksBB[1][i] = PawnAttacks(pawnBB, Piece.Black);
        }
    }

    void CalculateAllRookAttacks() {
        for (int square = 0; square < 64; square++) {
            int relevantBitsCount = magicBitboard.RookBits[square];
            int occupancyVariations = 1 << relevantBitsCount;

            rookAttacksBB[square] = new ulong[occupancyVariations];

            for (int index = 0; index < occupancyVariations; index++) {
                ulong occupancy = magicBitboard.GenerateOccupancy(index, relevantBitsCount, magicBitboard.rookMasks[square]);
                int magicIndex = (int)((occupancy * magicBitboard.RookMagicsEntries[square].magic) >> (64 - relevantBitsCount));
                rookAttacksBB[square][magicIndex] = magicBitboard.RookAttack(square, occupancy);
            }
        }
    }

    void CalculateAllBishopAttacks() {
        for (int square = 0; square < 64; square++) {
            int relevantBitsCount = magicBitboard.BishopBits[square];
            int occupancyVariations = 1 << relevantBitsCount;

            bishopAttacksBB[square] = new ulong[occupancyVariations];

            for (int index = 0; index < occupancyVariations; index++) {
                ulong occupancy = magicBitboard.GenerateOccupancy(index, relevantBitsCount, magicBitboard.bishopMasks[square]);
                ulong magicIndex = (occupancy * magicBitboard.BishopMagicsEntries[square].magic) >> (64 - relevantBitsCount);
                bishopAttacksBB[square][magicIndex] = magicBitboard.BishopAttack(square, occupancy);
            }
        }
    }

    public int TriangularIndex(int sq1, int sq2) {
        int d = sq1 - sq2; //diff
        d &= d >> 31; //only if negative
        sq2 += d; //min
        sq1 -= d; //max
        sq2 *= sq2 ^ 127;
        return (sq2 >> 1) + sq1;
    }

    void CalculateAllInBetween() {
        for (int sq1 = 0; sq1 < 64; sq1++) {
            for (int sq2 = 0; sq2 < 64; sq2++) {
                if (triangleInBetween[TriangularIndex(sq1, sq2)] != 0UL) {
                    continue;
                }
                triangleInBetween[TriangularIndex(sq1, sq2)] = BitBoardHelper.InBetween(sq1, sq2);
            }
        }
    }

    public ulong GetInBetween(int sq1, int sq2) {
        //Debug.Log(BitBoardHelper.InBetween(sq1, sq2).ToString("X16") + " triangle index: " + TriangularIndex(sq1, sq2).ToString() + " read between: " + triangleInBetween[TriangularIndex(sq1, sq2)].ToString("X16"));
        return triangleInBetween[TriangularIndex(sq1, sq2)];
    }

    public ulong GetInBetweenInclusive(int sq1, int sq2) {
        return GetInBetween(sq1, sq2) | 1UL << sq1 | 1UL << sq2;
    }

}
