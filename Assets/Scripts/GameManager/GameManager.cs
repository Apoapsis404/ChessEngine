using UnityEngine;

public class GameManager : MonoBehaviour {

    //[SerializeField]
    public Board board;
    public BoardUI boardUI;
    public CalculateMoveArrays calcMoveArrays;

    void Awake() {
        calcMoveArrays = FindAnyObjectByType<CalculateMoveArrays>();

        board = FindFirstObjectByType<Board>();
        boardUI = FindFirstObjectByType<BoardUI>();
    }
}
