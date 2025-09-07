using JetBrains.Annotations;
using PlasticPipe.PlasticProtocol.Messages;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Board))]
public class BoardEditor : Editor {

    public override void OnInspectorGUI() {
        base.OnInspectorGUI();
        Board board = target as Board;

        if (GUILayout.Button("Redraw")) {
            board.RedrawBoard();
        }

        EditorGUILayout.Separator();
        EditorGUILayout.LabelField("Highlights", EditorStyles.boldLabel);

        if (GUILayout.Button(board.highlight ? "Disable Highlights" : "Enable Highlights")) {
            board.highlight = !board.highlight;
            board.RedrawBoard();
        }

        EditorGUI.BeginChangeCheck();

        SerializedProperty highlightTypeProp = serializedObject.FindProperty("highlightType");
        serializedObject.Update();
        EditorGUILayout.PropertyField(highlightTypeProp);

        if (EditorGUI.EndChangeCheck()) {
            highlightTypeProp.serializedObject.ApplyModifiedProperties();
            board.RedrawBoard();
        }

        EditorGUILayout.Separator();
        EditorGUILayout.LabelField("Highlight Bit Boards", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();
        SerializedProperty pcProp = serializedObject.FindProperty("bitBoardSelector");
        serializedObject.Update();
        EditorGUILayout.PropertyField(pcProp);

        if (EditorGUI.EndChangeCheck()) {
            pcProp.serializedObject.ApplyModifiedProperties();
            board.RedrawBoard();
        }


        if (GUILayout.Button("Draw Bitboard")) {
            board.DrawBitBoard(pcProp.intValue);
        }

        EditorGUILayout.Separator();
        EditorGUILayout.LabelField("Highlight Moves", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();
        SerializedProperty pieceToMoveProp = serializedObject.FindProperty("pieceToMove");
        serializedObject.Update();
        EditorGUILayout.PropertyField(pieceToMoveProp);
        if (EditorGUI.EndChangeCheck()) {
            pieceToMoveProp.serializedObject.ApplyModifiedProperties();
            board.RedrawBoard();
        }
    }
}
