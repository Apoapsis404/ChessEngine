using UnityEngine;
[System.Serializable]
public struct Move {

    public ushort moveValue;

    //Flags
    public const int NoFlag = 0b0000;
    public const int CastlingFlag = 0b0001;
    public const int PawnTwoSquaresFlag = 0b0010;
    public const int PawnPromotionFlag = 0b0011;
    public const int EnPassantFlag = 0b0100;

    //Masks
    public const ushort startSquareMask = 0b0000000000111111;
    public const ushort endSquareMask = 0b0000111111000000;
    public const ushort flagMask = 0b1111000000000000;

    public Move(ushort moveValue) {
        this.moveValue = moveValue;
    }

    public Move(int from, int to) {
        this.moveValue = (ushort)(from | to << 6);
    }

    public Move(int from, int to, int flag) {
        this.moveValue = (ushort)(from | to << 6 | flag << 12);
    }
}
