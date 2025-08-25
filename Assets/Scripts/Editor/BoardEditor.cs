using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Board))]
public class BoardEditor : Editor {


    public override void OnInspectorGUI() {
        base.OnInspectorGUI();
        Board board = (target as Board);

        if (GUILayout.Button("Redraw")) {
            board.RedrawBoard();
        }

    }
}
