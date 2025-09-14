using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(BoardUI))]
public class BoardEditor : Editor {

    public override void OnInspectorGUI() {
        base.OnInspectorGUI();
        BoardUI boardUI = target as BoardUI;

        if (boardUI.bitBoard == null) {
            EditorGUILayout.HelpBox("Highlights need game to be initialized. Start a game to initialize.", MessageType.Info);
            return;
        }
        if (GUILayout.Button("Redraw")) {
            boardUI.RedrawBoard();
        }

        EditorGUILayout.Separator();
        EditorGUILayout.LabelField("Highlights", EditorStyles.boldLabel);

        if (GUILayout.Button(boardUI.highlight ? "Disable Highlights" : "Enable Highlights")) {
            boardUI.highlight = !boardUI.highlight;
            boardUI.RedrawBoard();
        }

        EditorGUI.BeginChangeCheck();

        SerializedProperty highlightTypeProp = serializedObject.FindProperty("highlightType");
        serializedObject.Update();
        EditorGUILayout.PropertyField(highlightTypeProp);

        if (EditorGUI.EndChangeCheck()) {
            highlightTypeProp.serializedObject.ApplyModifiedProperties();
            boardUI.RedrawBoard();
        }

        EditorGUILayout.Separator();
        EditorGUILayout.LabelField("Highlight Bit Boards", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();
        SerializedProperty pcProp = serializedObject.FindProperty("bitBoardSelector");
        serializedObject.Update();
        EditorGUILayout.PropertyField(pcProp);

        if (EditorGUI.EndChangeCheck()) {
            pcProp.serializedObject.ApplyModifiedProperties();
            boardUI.RedrawBoard();
        }


        if (pcProp.intValue == 20) {
            string bitboardString = EditorGUILayout.TextField("Bitboard: ", boardUI.bitBoardHighlight.ToString("X16"));
            if (bitboardString != boardUI.bitBoardHighlight.ToString("X64")) {
                if (ulong.TryParse(bitboardString, System.Globalization.NumberStyles.HexNumber, null, out ulong result)) {
                    boardUI.bitBoardHighlight = result;
                    boardUI.RedrawBoard();
                } else {
                    EditorGUILayout.HelpBox("Invalid bitboard format. Please enter a valid hexadecimal string.", MessageType.Error);
                }
            }
        }


        if (GUILayout.Button("Draw Bitboard")) {
            boardUI.DrawBitBoard(pcProp.intValue);
        }

        EditorGUILayout.Separator();
        EditorGUILayout.LabelField("Highlight Moves", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();
        SerializedProperty pieceToMoveProp = serializedObject.FindProperty("pieceToMove");
        serializedObject.Update();
        EditorGUILayout.PropertyField(pieceToMoveProp);
        if (EditorGUI.EndChangeCheck()) {
            pieceToMoveProp.serializedObject.ApplyModifiedProperties();
            boardUI.RedrawBoard();
        }
    }
}
