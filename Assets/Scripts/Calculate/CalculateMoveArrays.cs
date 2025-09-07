using UnityEngine;

public class CalculateMoveArrays : MonoBehaviour {

    public ulong[] kingMovesBB = new ulong[64];
    public ulong[] knightMovesBB = new ulong[64];
    public ulong[][] pawnAttacksBB = new ulong[2][]; //0 = white, 1 = black

    BitBoardHelper bbHelper = new();

    void Start() {

        pawnAttacksBB[0] = new ulong[64];
        pawnAttacksBB[1] = new ulong[64];

        CalculateKingMoves();
        CalculateKnightMoves();
        CalculatePawnAttacks();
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

}
