using UnityEngine;

public class BitBoardHelper {

    public const ulong notAFile = 0xfefefefefefefefe;
    public const ulong notHFile = 0x7f7f7f7f7f7f7f7f;

    public ulong ShiftSouth(ulong bb) { return bb >> 8; }
    public ulong ShiftNorth(ulong bb) { return bb << 8; }
    public ulong ShiftEast(ulong bb) { return (bb << 1) & notAFile; }
    public ulong ShiftNortheast(ulong bb) { return (bb << 9) & notAFile; }
    public ulong ShiftSoutheast(ulong bb) { return (bb >> 7) & notAFile; }
    public ulong ShiftWest(ulong bb) { return (bb >> 1) & notHFile; }
    public ulong ShiftSouthwest(ulong bb) { return (bb >> 9) & notHFile; }
    public ulong ShiftNorthwest(ulong bb) { return (bb << 7) & notHFile; }

    //Caslting mask
    public const ulong whiteKingSideEmptyMask = 0x0000000000000060;
    public const ulong whiteQueenSideEmptyMask = 0x000000000000000E;
    public const ulong blackKingSideEmptyMask = 0x6000000000000000;
    public const ulong blackQueenSideEmptyMask = 0x0E000000000000;

    public const ulong whiteKingSideAttackMask = 0x00000000000000F0;
    public const ulong whiteQueenSideAttackMask = 0x000000000000001F;
    public const ulong blackKingSideAttackMask = 0xF000000000000000;
    public const ulong blackQueenSideAttackMask = 0x1F000000000000;

    public bool CalculateCastleRights(ulong emptyBB, ulong attackedBB, bool whiteToMove, bool kingSide) {
        if (whiteToMove) {
            if (kingSide) {
                return (emptyBB & whiteKingSideEmptyMask) == whiteKingSideEmptyMask && (attackedBB & whiteKingSideAttackMask) == 0;
            } else {
                return (emptyBB & whiteQueenSideEmptyMask) == whiteQueenSideEmptyMask && (attackedBB & whiteQueenSideAttackMask) == 0;
            }
        } else {
            if (kingSide) {
                return (emptyBB & blackKingSideEmptyMask) == blackKingSideEmptyMask && (attackedBB & blackKingSideAttackMask) == 0;
            } else {
                return (emptyBB & blackQueenSideEmptyMask) == blackQueenSideEmptyMask && (attackedBB & blackQueenSideAttackMask) == 0;
            }
        }
    }

    public static ulong InBetween(int sq1, int sq2) {
        const ulong m1 = ulong.MaxValue;
        const ulong a2a7 = 0x0001010101010100;
        const ulong b2g7 = 0x0040201008040200;
        const ulong h1b7 = 0x0002040810204080;
        ulong btwn, line, rank, file;

        btwn = (m1 << sq1) ^ (m1 << sq2);
        file = (ulong)((sq2 & 7) - (sq1 & 7));
        rank = (ulong)(((sq2 | 7) - sq1) >> 3);
        line = ((file & 7UL) - 1UL) & a2a7;
        line += 2 * ((rank & 7) - 1) >> 58;
        line += (((rank - file) & 15) - 1) & b2g7;
        line += (((rank + file) & 15) - 1) & h1b7;
        line *= btwn & (ulong)-(long)btwn; // eww!
        return line & btwn;
    }

    public ulong CalculateEnPassantBB(int file, bool whiteToMove = true) {
        if (file < 0 || file > 7) return 0;
        ulong epBB = (ulong)0b1 << (whiteToMove ? (file + 8 * 5) : (file + 8 * 2));
        return epBB;
    }

    public static int PopCount(ulong bb) {
        int count;
        for (count = 0; bb != 0; count++) {
            bb &= bb - 1; // clear the least significant bit set
        }
        return count;
    }
}
