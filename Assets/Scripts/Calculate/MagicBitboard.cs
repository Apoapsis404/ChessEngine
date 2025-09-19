using UnityEngine;
using System;
using UnityEngine.UI;
using System.Collections.Generic;

public class MagicBitboard : MonoBehaviour {

    // Masks
    public ulong[] rookMasks = new ulong[64];
    public ulong[] bishopMasks = new ulong[64];


    [Serializable]
    public struct MagicEntry {
        public ulong mask;
        public ulong magic;

        public MagicEntry(ulong mask, ulong magic) {
            this.mask = mask;
            this.magic = magic;
        }

        public override string ToString() {
            return "Mask: " + mask.ToString() + ", magic: " + magic.ToString();
        }
    }

    private System.Random _random = new System.Random();
    public ulong GenerateRandomUlong() {
        byte[] buffer = new byte[8];
        _random.NextBytes(buffer);
        return BitConverter.ToUInt64(buffer, 0);
    }


    //Algorithm from Tord Romstad at https://www.chessprogramming.org/Looking_for_Magics#Feeding_in_Randoms

    ulong GenerateMagicNumber() {
        return GenerateRandomUlong() & GenerateRandomUlong() & GenerateRandomUlong();
    }

    int BitCount(ulong bb) {
        int count = 0;
        while (bb != 0) {
            bb &= bb - 1;
            count++;
        }
        return count;
    }

    readonly int[] BitTable = {
            63, 30, 3, 32, 25, 41, 22, 33, 15, 50, 42, 13, 11, 53, 19, 34, 61, 29, 2,
            51, 21, 43, 45, 10, 18, 47, 1, 54, 9, 57, 0, 35, 62, 31, 40, 4, 49, 5, 52,
            26, 60, 6, 23, 44, 46, 27, 56, 16, 7, 39, 48, 24, 59, 14, 12, 55, 38, 28,
            58, 20, 37, 17, 36, 8
    };

    int PopFirstBit(ref ulong bb) {
        ulong b = bb ^ (bb - 1);
        uint fold = (uint)((b & 0xffffffff) ^ (b >> 32));
        bb &= bb - 1;
        return BitTable[(fold * 0x783a9b23) >> 26];
    }

    public ulong GenerateOccupancy(int index, int bitsInMask, ulong attackMask) {
        ulong occupancy = 0;
        for (int count = 0; count < bitsInMask; count++) {
            int square = PopFirstBit(ref attackMask);
            if ((index & (1 << count)) != 0) {
                occupancy |= (1UL << square);
            }
        }
        return occupancy;
    }

    ulong RookMask(int square) {
        ulong mask = 0;
        int rank = square / 8;
        int file = square % 8;

        for (int r = rank + 1; r <= 6; r++) mask |= (1UL << (file + r * 8));
        for (int r = rank - 1; r >= 1; r--) mask |= (1UL << (file + r * 8));
        for (int f = file + 1; f <= 6; f++) mask |= (1UL << (f + rank * 8));
        for (int f = file - 1; f >= 1; f--) mask |= (1UL << (f + rank * 8));

        return mask;
    }

    void GenerateAllRookMasks() {
        for (int square = 0; square < 64; square++) {
            rookMasks[square] = RookMask(square);
        }
    }

    ulong BishopMask(int square) {
        ulong mask = 0;
        int rank = square / 8;
        int file = square % 8;

        for (int r = rank + 1, f = file + 1; r <= 6 && f <= 6; r++, f++) mask |= (1UL << (f + r * 8));
        for (int r = rank + 1, f = file - 1; r <= 6 && f >= 1; r++, f--) mask |= (1UL << (f + r * 8));
        for (int r = rank - 1, f = file + 1; r >= 1 && f <= 6; r--, f++) mask |= (1UL << (f + r * 8));
        for (int r = rank - 1, f = file - 1; r >= 1 && f >= 1; r--, f--) mask |= (1UL << (f + r * 8));

        return mask;
    }

    void GenerateAllBishopMasks() {
        for (int square = 0; square < 64; square++) {
            bishopMasks[square] = BishopMask(square);
        }
    }

    public ulong RookAttack(int square, ulong block) {
        ulong attacks = 0;
        int rank = square / 8;
        int file = square % 8;

        for (int r = rank + 1; r <= 7; r++) {
            attacks |= (1UL << (file + r * 8));
            if (((1UL << (file + r * 8)) & block) != 0) break;
        }
        for (int r = rank - 1; r >= 0; r--) {
            attacks |= (1UL << (file + r * 8));
            if (((1UL << (file + r * 8)) & block) != 0) break;
        }
        for (int f = file + 1; f <= 7; f++) {
            attacks |= (1UL << (f + rank * 8));
            if (((1UL << (f + rank * 8)) & block) != 0) break;
        }
        for (int f = file - 1; f >= 0; f--) {
            attacks |= (1UL << (f + rank * 8));
            if (((1UL << (f + rank * 8)) & block) != 0) break;
        }

        return attacks;
    }

    public ulong BishopAttack(int square, ulong block) {
        ulong attacks = 0;
        int rank = square / 8;
        int file = square % 8;

        for (int r = rank + 1, f = file + 1; r <= 7 && f <= 7; r++, f++) {
            attacks |= (1UL << (f + r * 8));
            if (((1UL << (f + r * 8)) & block) != 0) break;
        }
        for (int r = rank + 1, f = file - 1; r <= 7 && f >= 0; r++, f--) {
            attacks |= (1UL << (f + r * 8));
            if (((1UL << (f + r * 8)) & block) != 0) break;
        }
        for (int r = rank - 1, f = file + 1; r >= 0 && f <= 7; r--, f++) {
            attacks |= (1UL << (f + r * 8));
            if (((1UL << (f + r * 8)) & block) != 0) break;
        }
        for (int r = rank - 1, f = file - 1; r >= 0 && f >= 0; r--, f--) {
            attacks |= (1UL << (f + r * 8));
            if (((1UL << (f + r * 8)) & block) != 0) break;
        }

        return attacks;
    }

    int TransformKey(ulong key, ulong magic, int bits) {
        return (int)((key * magic) >> (64 - bits));
    }

    MagicEntry FindMagic(int square, int relevantBits, bool isRook) {
        ulong[] occupancies = new ulong[1 << relevantBits];
        ulong[] attacks = new ulong[1 << relevantBits];
        ulong[] usedAttacks = new ulong[1 << relevantBits];

        ulong attackMask = isRook ? rookMasks[square] : bishopMasks[square];
        int occupancyIndices = BitCount(attackMask);



        for (int index = 0; index < (1 << occupancyIndices); index++) {
            occupancies[index] = GenerateOccupancy(index, occupancyIndices, attackMask);
            attacks[index] = isRook ? RookAttack(square, occupancies[index]) : BishopAttack(square, occupancies[index]);
        }

        for (int k = 0; k < 100000000; k++) {
            ulong magic = GenerateMagicNumber();
            if (BitCount((attackMask * magic) & 0xFF00000000000000) < 6) continue;

            Array.Fill(usedAttacks, 0UL);

            bool fail = false;
            for (int index = 0; index < (1 << occupancyIndices); index++) {
                int magicIndex = TransformKey(occupancies[index], magic, relevantBits);
                if (usedAttacks[magicIndex] == 0) {
                    usedAttacks[magicIndex] = attacks[index];
                } else if (usedAttacks[magicIndex] != attacks[index]) {
                    fail = true;
                    break;
                }
            }
            if (!fail) {
                MagicEntry magicEntry = new MagicEntry { mask = attackMask, magic = magic };
                return magicEntry;
            }
        }
        Debug.LogError("Failed to find magic number for square " + square);
        return new MagicEntry { mask = 0, magic = 0 };
    }

    public readonly int[] RookBits = { 12, 11, 11, 11, 11, 11, 11, 12,
                             11, 10, 10, 10, 10, 10, 10, 11,
                             11, 10, 10, 10, 10, 10, 10, 11,
                             11, 10, 10, 10, 10, 10, 10, 11,
                             11, 10, 10, 10, 10, 10, 10, 11,
                             11, 10, 10, 10, 10, 10, 10, 11,
                             11, 10, 10, 10, 10, 10, 10, 11,
                             12, 11, 11, 11, 11, 11, 11, 12 };

    public readonly int[] BishopBits = { 6, 5, 5, 5, 5, 5, 5, 6,
                               5, 5, 5, 5, 5, 5, 5, 5,
                               5, 5, 7, 7, 7, 7, 5, 5,
                               5, 5, 7, 9, 9, 7, 5, 5,
                               5, 5, 7, 9, 9, 7, 5, 5,
                               5, 5, 7, 7, 7, 7, 5, 5,
                               5, 5, 5, 5, 5, 5, 5, 5,
                               6, 5, 5, 5, 5, 5, 5, 6 };

    public MagicEntry[] RookMagicsEntries = new MagicEntry[64];
    public MagicEntry[] BishopMagicsEntries = new MagicEntry[64];

    public void InitializeMagicBitboards() {
        RookMagicsEntries = new MagicEntry[64];
        BishopMagicsEntries = new MagicEntry[64];

        GenerateAllRookMasks();
        GenerateAllBishopMasks();

        Debug.Log("Initializing Magic Bitboards...");

        for (int square = 0; square < 64; square++) {
            RookMagicsEntries[square] = FindMagic(square, RookBits[square], true);
            BishopMagicsEntries[square] = FindMagic(square, BishopBits[square], false);
            //Debug.Log("Square " + square + " Rook Magic: " + RookMagicsEntries[square].magic.ToString("X16") + " Bishop Magic: " + BishopMagicsEntries[square].magic.ToString("X16"));
        }
    }

    public bool ReadEntriesAndMasks(SaveCalcs calcs) {
        GenerateAllRookMasks();
        GenerateAllBishopMasks();

        List<MagicEntry[]> magicEntries = calcs.LoadMagics();
        RookMagicsEntries = magicEntries[0];
        BishopMagicsEntries = magicEntries[1];

        return true;

    }

}
