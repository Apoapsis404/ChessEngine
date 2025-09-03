using UnityEngine;

public class BitBoardHelper {

    public const ulong notAFile = 0xfefefefefefefefe;
    public const ulong notHFile = 0x7f7f7f7f7f7f7f7f;

    public ulong shiftSouth(ulong bb) { return bb >> 8; }
    public ulong shiftNorth(ulong bb) { return bb << 8; }
    public ulong shiftEast(ulong bb) { return (bb << 1) & notAFile; }
    public ulong shiftNortheast(ulong bb) { return (bb << 9) & notAFile; }
    public ulong shiftSoutheast(ulong bb) { return (bb >> 7) & notAFile; }
    public ulong shiftWest(ulong bb) { return (bb >> 1) & notHFile; }
    public ulong shiftSouthwest(ulong bb) { return (bb >> 9) & notHFile; }
    public ulong shiftNorthwest(ulong bb) { return (bb << 7) & notHFile; }


}
