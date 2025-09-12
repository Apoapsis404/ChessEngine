using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CalculateMoveArrays))]
public class CalculateEditor : Editor {


    public override void OnInspectorGUI() {
        base.OnInspectorGUI();
        CalculateMoveArrays calc = target as CalculateMoveArrays;

        if (GUILayout.Button("Calculate Magic Moves")) {
            calc.CalculateMagicBitboards();
        }
    }
}
