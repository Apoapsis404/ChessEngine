using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Perft))]
public class PerftEditor : Editor {

    private string depthStr = "Depth: ";
    private string fenString = FenUtility.StartPositionFEN;
    private string iterationsStr = "Iterations: ";

    public override void OnInspectorGUI() {
        base.OnInspectorGUI();
        Perft perft = target as Perft;

        if (perft.board == null) {
            EditorGUILayout.HelpBox("Perft needs game to be initialized. Start a game to initialize.", MessageType.Info);
            //return;
        }

        GUILayout.BeginVertical();
        GUILayout.Label("Perft Tests", EditorStyles.boldLabel);

        fenString = EditorGUILayout.TextField("FEN: ", fenString);

        depthStr = EditorGUILayout.TextField("Depth: ", depthStr);
        if (!int.TryParse(depthStr, out int depth) || depth < 1) {
            depthStr = "1";
        }

        if (GUILayout.Button("Run Single Perft Test")) {
            perft.SingleTest(fenString, int.Parse(depthStr));
        }

        if (GUILayout.Button("Run Perft Suite")) {
            perft.Suite(fenString, int.Parse(depthStr));
        }


        GUILayout.Label("Speed Tests", EditorStyles.boldLabel);

        iterationsStr = EditorGUILayout.TextField("Iterations: ", iterationsStr);
        if (!int.TryParse(iterationsStr, out int iterations) || iterations < 1) {
            iterationsStr = "1";
        }

        if (GUILayout.Button("Run Move Generation Speed Test")) {
            perft.MoveGenerationSpeedTest(fenString, int.Parse(iterationsStr));
        }

        GUILayout.EndVertical();
    }
}
