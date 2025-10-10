using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Perft))]
public class PerftEditor : Editor {

    private string depthStr = "Depth: ";
    private string fenString = "FEN: ";

    public override void OnInspectorGUI() {
        base.OnInspectorGUI();
        Perft perft = target as Perft;

        if (perft.board == null) {
            EditorGUILayout.HelpBox("Perft needs game to be initialized. Start a game to initialize.", MessageType.Info);
            return;
        }

        GUILayout.BeginVertical();
        GUILayout.Label("Perft Tests", EditorStyles.boldLabel);

        fenString = EditorGUILayout.TextField(fenString);
        if (fenString != FenUtility.StartPositionFEN) {
            fenString = FenUtility.StartPositionFEN;
        }

        depthStr = EditorGUILayout.TextField(depthStr);
        if (!int.TryParse(depthStr, out int depth) || depth < 0) {
            depthStr = "0";
        }

        if (GUILayout.Button("Run Single Perft Test")) {
            perft.SingleTest(fenString, int.Parse(depthStr));
        }

        if (GUILayout.Button("Run Perft Suite")) {
            perft.Suite(fenString, int.Parse(depthStr));
        }
        GUILayout.EndVertical();
    }
}
