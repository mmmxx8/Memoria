using UnityEngine;
using System.Collections.Generic;

public class BookPuzzleManager : MonoBehaviour
{
    public static BookPuzzleManager Instance;

    [Header("Success Rewards")]
    public GameObject prizeBook;

    [Header("Puzzle Configuration")]
    public List<Transform> slots; // Assign Slot1, Slot2, Slot3 in Inspector
    public List<string> correctOrder = new List<string> { "boook", "boook (2)", "boook (1)" };

    private List<GameObject> placedBooks = new List<GameObject>();

    void Awake() => Instance = this;

    public void AddBook(GameObject book, InteractableItem bookItem, InteractableItem slotItem)
    {
        if (!placedBooks.Contains(book)) placedBooks.Add(book);

        bookItem.currentOccupantSlot = slotItem;
        slotItem.isBookSlot = false;

        if (placedBooks.Count == 3) CheckOrder();
    }

    public void ResetPuzzle()
    {
        foreach (GameObject book in placedBooks)
        {
            InteractableItem item = book.GetComponent<InteractableItem>();
            if (item.currentOccupantSlot != null)
            {
                item.currentOccupantSlot.isBookSlot = true;
                item.currentOccupantSlot = null;
            }

            book.transform.position = item.originalPosition;
            book.transform.rotation = item.originalRotation;
            book.layer = LayerMask.NameToLayer("Interactable");
            book.transform.SetParent(null);
        }

        placedBooks.Clear();
        if (UIManager.Instance != null) UIManager.Instance.ShowMessage("Books returned to original spots.");
    }

    private void CheckOrder()
    {
        bool isCorrect = true;

        for (int i = 0; i < slots.Count; i++)
        {
            string bookName = GetBookInSlot(slots[i]);
            if (bookName != correctOrder[i])
            {
                isCorrect = false;
                break;
            }
        }

        if (isCorrect)
        {
            if (UIManager.Instance != null) UIManager.Instance.ShowMessage("You hear a sound to your left...");
            if (prizeBook != null)
            {
                prizeBook.SetActive(true);
            }
        }
        else
        {
            if (UIManager.Instance != null) UIManager.Instance.ShowMessage("This doesn't look correct... press [R] to reset");
        }
    }

    private string GetBookInSlot(Transform slotTransform)
    {
        GameObject closestBook = null;
        float closestDistance = 0.2f;

        foreach (GameObject book in placedBooks)
        {
            float dist = Vector3.Distance(book.transform.position, slotTransform.position);
            if (dist < closestDistance)
            {
                closestDistance = dist;
                closestBook = book;
            }
        }
        return closestBook != null ? closestBook.name : "Empty";
    }

    public bool HasPlacedBooks() => placedBooks.Count > 0;
}