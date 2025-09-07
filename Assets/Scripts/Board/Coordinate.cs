using System;
using Unity.Collections;
using UnityEngine;

public class Coordinate {
    public static int IndexFromMousePos(Vector2 mousePos) {
        int x = Mathf.FloorToInt(mousePos.x) + 4;
        int y = Mathf.FloorToInt(mousePos.y) + 4;
        int index = 8 * y + x;

        return Mathf.Min(x, y) < 0 || Mathf.Max(x, y) > 7 ? -1 : index;
    }

    public static uint FileFromSquareName(String fileName) {
        return (uint)fileName.ToLower()[0] - 64;
    }

    public static string SquareNameFromCoordinate(int rank, int file) {
        const string fileNames = "abcdefgh";
        //const string rankNames = "12345678";
        return fileNames[file] + "" + (rank + 1);
    }

    public static string SquareNameFromIndex(int index) {
        return SquareNameFromCoordinate(RankFromIndex(index), FileFromIndex(index));
    }

    public static Vector3 PositionFromCoord(int file, int rank, float depth = 0) {
        return new(-3.5f + file, -3.5f + rank, depth);
    }

    public static int IndexFromFileAndRank(int file, int rank) {
        int idx = rank * 8 + file;
        return idx;
    }

    public static int RankFromIndex(int index) {
        return index / 8;
    }

    public static int FileFromIndex(int index) {
        return index % 8;
    }

}
