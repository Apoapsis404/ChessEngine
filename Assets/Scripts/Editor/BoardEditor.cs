using JetBrains.Annotations;
using PlasticPipe.PlasticProtocol.Messages;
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

        EditorGUILayout.Separator();
        EditorGUILayout.LabelField("Bit Boards", EditorStyles.boldLabel);

        SerializedProperty pcProp = serializedObject.FindProperty("bitBoardSelector");
        EditorGUILayout.PropertyField(pcProp);
        serializedObject.ApplyModifiedProperties();

        if (GUILayout.Button("Draw Bitboard")) {
            board.DrawBitBoard(pcProp.intValue);
        }

    }
}
