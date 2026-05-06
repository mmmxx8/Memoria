using UnityEngine;

public class BoardClickTrigger : MonoBehaviour
{
    public ClassRoomClue clue;
    private bool isLocked = false;

    void OnMouseDown()
    {
        if (isLocked) return;
        if (GameManager.Instance.IsGameEnded()) return;

        clue.OpenPuzzle(); 

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LockAsWon()
    {
        isLocked = true;
    }

    public void LockAsLost()
    {
        isLocked = true;
    }
}