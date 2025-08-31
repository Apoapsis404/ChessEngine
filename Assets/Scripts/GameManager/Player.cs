using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(GameManager))]
public class Player : MonoBehaviour {

    public enum InputState {
        None,
        PieceSelected,
        DraggingPiece
    };

    [SerializeField]
    InputState currentInput;

    Camera cam;
    GameManager gameManager;

    [SerializeField]
    Move move;

    [SerializeField]
    Board board;

    public void Start() {
        Debug.Log("Started Player");
        cam = Camera.main;
        currentInput = InputState.None;
        gameManager = GetComponent<GameManager>();
        move = new(0, 0);
        board = FindFirstObjectByType<Board>();
    }

    public void Update() {
        HandleInput();
    }

    public void HandleInput() {

        Vector2 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        //Debug.Log(mousePos);

        if (currentInput == InputState.None) {
            HandlePieceSelection(mousePos);
        } else if (currentInput == InputState.DraggingPiece) {
            HandleDraggingPiece(mousePos);
        } else if (currentInput == InputState.PieceSelected) {
            HandleSelectedPiece(mousePos);
        }
    }

    void HandlePieceSelection(Vector2 mousePos) {
        if (Input.GetMouseButtonDown(0)) {
            //Debug.Log("Handle Piece Selection");
            int index = Coordinate.IndexFromMousePos(mousePos);
            //Debug.Log(index);
            if (index == -1 || board.GetPieceFromIndex(index) == 0) {
                return;
            }
            currentInput = InputState.PieceSelected;
            move.moveValue = (ushort)(move.moveValue | index);
        }
    }

    void HandleDraggingPiece(Vector2 mousePos) {
        return;
    }

    void HandleSelectedPiece(Vector2 mousePos) {
        if (Input.GetMouseButtonDown(0)) {
            //Debug.Log("Handle Selected Piece");
            int index = Coordinate.IndexFromMousePos(mousePos);

            currentInput = InputState.None;
            if (index == -1) {
                return;
            }
            move.moveValue = (ushort)(move.moveValue | index << 6);
            board.MakeMove(move);
            move.moveValue = 0;
        }
    }

}
