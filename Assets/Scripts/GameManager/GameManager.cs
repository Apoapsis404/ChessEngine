using UnityEngine;

public class GameManager : MonoBehaviour {

    //[SerializeField]
    public Board board;
    public BoardUI boardUI;
    public CalculateMoveArrays calcMoveArrays;

    void Awake() {
        Debug.Log("σωφ");
        calcMoveArrays = FindAnyObjectByType<CalculateMoveArrays>();

        board = FindFirstObjectByType<Board>();
        boardUI = FindFirstObjectByType<BoardUI>();
    }
}
