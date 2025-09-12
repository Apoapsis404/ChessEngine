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
