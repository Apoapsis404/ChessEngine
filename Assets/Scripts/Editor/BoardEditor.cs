using JetBrains.Annotations;
using PlasticPipe.PlasticProtocol.Messages;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Board))]
public class BoardEditor : Editor {

    public override void OnInspectorGUI() {
        base.OnInspectorGUI();
        Board board = target as Board;

        if (board.bitBoard == null) {
            EditorGUILayout.HelpBox("Highlights need game to be initialized. Start a game to initialize.", MessageType.Info);
            return;
        }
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


        if (pcProp.intValue == 20) {
            string bitboardString = EditorGUILayout.TextField("Bitboard: ", board.bitBoardHighlight.ToString("X16"));
            if (bitboardString != board.bitBoardHighlight.ToString("X64")) {
                if (ulong.TryParse(bitboardString, System.Globalization.NumberStyles.HexNumber, null, out ulong result)) {
                    board.bitBoardHighlight = result;
                    board.RedrawBoard();
                } else {
                    EditorGUILayout.HelpBox("Invalid bitboard format. Please enter a valid hexadecimal string.", MessageType.Error);
                }
            }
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
