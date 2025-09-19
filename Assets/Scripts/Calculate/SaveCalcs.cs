using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;

public class SaveCalcs {

    ListData savedArrays;
    MagicData magicData;
    CalculateMoveArrays calcMoveArrays;

    //Consts
    public const int ReadBitboardFail = 1;
    public const int ReadMagicFail = 2;

    public SaveCalcs(CalculateMoveArrays calcMoveArrays) {
        savedArrays = new();
        magicData = new();

        savedArrays.arrayDatas = new();
        magicData.magicEntries = new();

        this.calcMoveArrays = calcMoveArrays;
    }

    public void Save() {
        AddArrays();
        AddMagics();

        string json = JsonUtility.ToJson(savedArrays);
        string filePath = Path.Combine(Application.persistentDataPath, "CalcedArrays.json");
        File.WriteAllText(filePath, json);
        Debug.Log("Data arrays saved to: " + filePath);


        json = JsonUtility.ToJson(magicData);
        filePath = Path.Combine(Application.persistentDataPath, "MagicEntries.json");
        File.WriteAllText(filePath, json);
        Debug.Log("Data magic entries saved to: " + filePath);
    }

    public List<ulong[]> LoadBB() {
        string filePath = Path.Combine(Application.persistentDataPath, "CalcedArrays.json");
        if (!File.Exists(filePath)) {
            Debug.LogWarning("Save file not found at: " + filePath);
            Debug.Log("Calculating bitboards instead!");
            return null;
            //return new List<ulong[]>() { null };
        }

        string json = File.ReadAllText(filePath);
        ListData loadArrays = JsonUtility.FromJson<ListData>(json);
        List<ulong[]> ulongs = new();

        int idx = 0;
        //Some magic numbers, but is just following the AddArrays order
        ulongs.Add(loadArrays.arrayDatas[idx++].ulongs); //kingMovesBB
        ulongs.Add(loadArrays.arrayDatas[idx++].ulongs); //knightMovesBB
        ulongs.Add(loadArrays.arrayDatas[idx++].ulongs); //whitePawnMovesBB
        ulongs.Add(loadArrays.arrayDatas[idx++].ulongs); //blackPawnMovesBB

        // Rook arrays
        for (int i = idx; i < idx + 64; i++) {
            ulongs.Add(loadArrays.arrayDatas[i].ulongs);
        }
        idx += 64;
        //Bishop arrays
        for (int i = idx; i < idx + 64; i++) {
            ulongs.Add(loadArrays.arrayDatas[i].ulongs);
        }
        idx += 64;

        ulongs.Add(loadArrays.arrayDatas[idx++].ulongs); //triangular arrays
        return ulongs;
    }

    public List<MagicBitboard.MagicEntry[]> LoadMagics() {
        string filePath = Path.Combine(Application.persistentDataPath, "MagicEntries.json");
        if (!File.Exists(filePath)) {
            Debug.LogWarning("Save file not found at: " + filePath);
            throw new Exception();
        }

        string json = File.ReadAllText(filePath);
        MagicData magicData = JsonUtility.FromJson<MagicData>(json);
        List<MagicBitboard.MagicEntry[]> mes = new() {
            magicData.magicEntries[0].magicEntry,
            magicData.magicEntries[1].magicEntry
        };
        return mes;
    }

    void AddArrays() {
        savedArrays.arrayDatas.Add(new ArrayData(calcMoveArrays.kingMovesBB));
        savedArrays.arrayDatas.Add(new ArrayData(calcMoveArrays.knightMovesBB));
        savedArrays.arrayDatas.Add(new ArrayData(calcMoveArrays.pawnAttacksBB[0]));
        savedArrays.arrayDatas.Add(new ArrayData(calcMoveArrays.pawnAttacksBB[1]));

        for (int i = 0; i < 64; i++) {
            savedArrays.arrayDatas.Add(new ArrayData(calcMoveArrays.rookAttacksBB[i]));
        }

        for (int i = 0; i < 64; i++) {
            savedArrays.arrayDatas.Add(new ArrayData(calcMoveArrays.bishopAttacksBB[i]));
        }

        savedArrays.arrayDatas.Add(new ArrayData(calcMoveArrays.triangleInBetween));
    }

    void AddMagics() {
        magicData.magicEntries.Add(new MagicEntryData(calcMoveArrays.magicBitboard.RookMagicsEntries));
        magicData.magicEntries.Add(new MagicEntryData(calcMoveArrays.magicBitboard.BishopMagicsEntries));
    }

    [Serializable]
    public class ArrayData {
        public ulong[] ulongs;

        public ArrayData(ulong[] ulongs) {
            this.ulongs = ulongs;
        }
    }

    [Serializable]
    public class ListData {
        public List<ArrayData> arrayDatas;
    }

    [Serializable]
    public class MagicEntryData {
        public MagicBitboard.MagicEntry[] magicEntry;

        public MagicEntryData(MagicBitboard.MagicEntry[] magicEntry) {
            this.magicEntry = magicEntry;
        }
    }

    [Serializable]
    public class MagicData {
        public List<MagicEntryData> magicEntries;
    }

}
