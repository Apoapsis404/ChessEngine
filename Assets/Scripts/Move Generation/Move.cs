using System;
using Unity.Profiling.Memory;
using UnityEngine;
[System.Serializable]
public struct Move {

    public ushort moveValue;

    //Flags
    public const int QuietFlag = 0b0000;
    public const int DoublePawnPushFlag = 0b0001;
    public const int KingCasleFlag = 0b0010;
    public const int QueenCasleFlag = 0b0011;
    public const int CapturesFlag = 0b0100;
    public const int EnPassantCaptureFlag = 0b0101;
    //public const int  = 0b0110;
    //public const int  = 0b0111;
    public const int KnightPromotionFlag = 0b1000;
    public const int BishopPromotionFlag = 0b1001;
    public const int RookPromotionFlag = 0b1010;
    public const int QueenPromotionFlag = 0b1011;
    public const int KnightPromotionCaptureFlag = 0b1100;
    public const int BishopPromotionCaptureFlag = 0b1101;
    public const int RookPromotionCaptureFlag = 0b1110;
    public const int QueenPromotionCaptureFlag = 0b1111;

    //Masks
    public const ushort toSquareMask = 0b0000000000111111;
    public const ushort fromSquareMask = 0b0000111111000000;
    public const ushort flagMask = 0b1111000000000000;
    public const ushort promotionMask = 0b1011;

    public Move(ushort moveValue) {
        this.moveValue = moveValue;
    }

    public Move(int from, int to) {
        this.moveValue = (ushort)(to | from << 6);
    }

    public Move(int from, int to, int flag) {
        this.moveValue = (ushort)(to | from << 6 | flag << 12);
    }

    public readonly int GetTo() {
        return moveValue & toSquareMask;
    }

    public readonly int GetFrom() {
        return (moveValue & fromSquareMask) >> 6;
    }

    public void SetTo(int to) {
        moveValue &= unchecked((ushort)~0x3f);
        moveValue |= (ushort)(to & toSquareMask);
    }

    public void SetFrom(int from) {
        moveValue &= unchecked((ushort)~0xfc0);
        moveValue |= (ushort)((from & 0x3f) << 6);
    }

    public readonly int GetPiece() {
        return (moveValue >> 8) & 0b1111;
    }

    public readonly int GetFlags() {
        return (moveValue & flagMask) >> 12;
    }

    public readonly bool IsFlag(int flag) {
        return ((moveValue & flagMask) >> 12) == flag;
    }

    public void SetFlag(int flag) {
        moveValue &= unchecked((ushort)~0xf000);
        moveValue |= (ushort)(flag << 12);
    }

    public readonly bool IsCapture() {
        return (GetFlags() & CapturesFlag) == CapturesFlag;
    }

    public readonly bool IsPromotion() {
        return (GetFlags() & 0b1000) == 0b1000;
    }

    public readonly bool IsEnPassant() {
        return IsFlag(EnPassantCaptureFlag);
    }

    public readonly bool IsCastle() {
        return IsFlag(KingCasleFlag) || IsFlag(QueenCasleFlag);
    }

    public readonly int GetPromotion() {
        return GetFlags() & promotionMask;
    }

    public override readonly string ToString() {
        return "From: " + Coordinate.SquareNameFromIndex(GetFrom()) + ", To: " + Coordinate.SquareNameFromIndex(GetTo()) + ", Flags: " + Convert.ToString(GetFlags(), 2).PadLeft(4, '0');
    }
}
