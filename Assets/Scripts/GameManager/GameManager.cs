using UnityEngine;

public class GameManager : MonoBehaviour {

    //[SerializeField]
    public Board board;

    void Start() {
        board = FindFirstObjectByType<Board>();
    }
}
