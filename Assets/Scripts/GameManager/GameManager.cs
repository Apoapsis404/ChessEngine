using UnityEngine;

public class GameManager : MonoBehaviour {

    //[SerializeField]
    public Board board;
    public BoardUI boardUI;
    public CalculateMoveArrays calcMoveArrays;

    [SerializeField] bool readInCalcs = false;
    public bool saveToFile = false;

    public bool customStartPos = false;
    public string fen;

    void Awake() {
        Debug.Log("σωφ");
        calcMoveArrays = FindAnyObjectByType<CalculateMoveArrays>();
        if (customStartPos) {
            board = new Board(fen);
        } else {
            board = new Board();
        }
        Debug.Log("Starting Timer!");
        float now = Time.realtimeSinceStartup;
        HandleCalcs();
        Debug.Log("Calcing took: " + (Time.realtimeSinceStartup - now).ToString() + " seconds!");
        board.calcMoveArrays = calcMoveArrays;
        boardUI = FindFirstObjectByType<BoardUI>();
    }

    void Start() {
        boardUI.board = board;
        boardUI.bitBoard = board.bitBoard;

        board.moveGen = new MoveGenerator(board);
        board.moveGen.GenerateMoves();
    }

    void HandleCalcs() {
        if (!readInCalcs) {
            calcMoveArrays.Calculate(saveToFile);
            return;
        }

        int ret = calcMoveArrays.ReadInCalcs();
        if (ret != 0) {
            calcMoveArrays.Calculate(true);
        }
    }
}
