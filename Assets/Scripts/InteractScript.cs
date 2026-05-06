using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

public class InteractionScript : MonoBehaviour
{
    public static bool hasCompletedOperatingRoom = false;
    public static bool hasCompletedLibrary = false;

    public float normalInteractRange = 3.0f;
    public float flashDriveInteractRange = 3.0f;
    public LayerMask interactableLayer;
    public Image crosshair;
    public Color normalColor = Color.blue;
    public Color hoverColor = Color.green;

    public static bool hasFlashDrive = false;
    private GameObject lastHoveredObject;
    private Camera cam;
    private GameObject currentlyHeldBook = null;

    void Start()
    {
        cam = GetComponentInChildren<Camera>() ?? Camera.main;
        if (crosshair != null) crosshair.color = normalColor;

        InteractableItem[] allItems = FindObjectsOfType<InteractableItem>();
        foreach (InteractableItem item in allItems)
        {
            if (item.isSyringe)
            {
                if (hasCompletedOperatingRoom && item.targetSceneName == "Operating RoomScene")
                {
                    item.gameObject.SetActive(false);
                }
                if (hasCompletedLibrary && item.targetSceneName == "library scene")
                {
                    item.gameObject.SetActive(false);
                }
            }
        }
    }

    void Update()
    {
        if (cam == null) return;

        // Reset Logic
        if (Keyboard.current.rKey.wasPressedThisFrame && BookPuzzleManager.Instance.HasPlacedBooks())
        {
            BookPuzzleManager.Instance.ResetPuzzle();
            return;
        }

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;
        float maxRange = Mathf.Max(normalInteractRange, flashDriveInteractRange);

        if (Physics.Raycast(ray, out hit, maxRange, interactableLayer))
        {
            GameObject hitObject = hit.collider.gameObject;
            InteractableItem item = hitObject.GetComponent<InteractableItem>();

            if (item != null)
            {
                if (hit.distance > normalInteractRange && !item.isFlashDrive)
                {
                    OnHoverExit();
                    return;
                }

                if (hitObject != lastHoveredObject) OnHoverEnter(hitObject);

                if (Keyboard.current.eKey.wasPressedThisFrame)
                {
                    if (item.isPrizeBook)
                    {
                        if (UIManager.Instance != null)
                            UIManager.Instance.ShowMessage("The last digit of the password is 4...");

                        InteractionScript.hasCompletedLibrary = true;

                        StartCoroutine(ReturnToLabAfterDelay(3f));
                        return;
                    }
                    else if (currentlyHeldBook != null && item.isBookSlot)
                    {
                        StartCoroutine(AnimateBook(currentlyHeldBook, hit.transform, false));
                        currentlyHeldBook = null;
                    }
                    else if (currentlyHeldBook == null && item.isBook)
                    {
                        currentlyHeldBook = hitObject;
                        StartCoroutine(AnimateBook(hitObject, cam.transform.Find("HoldPoint"), true));
                    }
                    else if (item.isPCCase && hasFlashDrive)
                    {
                        hitObject.GetComponent<PCCaseController>()?.InsertFlashDrive();
                    }
                    else if (item.isBoard)
                    {
                        if (GameManager.Instance != null && GameManager.Instance.IsGameEnded()) return;

                        if (item.boardClueScript != null)
                        {
                            item.boardClueScript.OpenPuzzle();
                            Cursor.lockState = CursorLockMode.None;
                            Cursor.visible = true;
                        }
                    }
                    else if (!item.isPCCase) { item.OnInteract(); }
                }

                if (Keyboard.current.iKey.wasPressedThisFrame && item.isSyringe) HandleSyringe(item, hitObject);
                if (Keyboard.current.pKey.wasPressedThisFrame && item.isSafe) hitObject.GetComponent<SafeController>()?.OpenPasswordUI();
                if (Keyboard.current.tKey.wasPressedThisFrame && item.isFlashDrive) TakeFlashDrive(hitObject);
            }
            else OnHoverExit();
        }
        else OnHoverExit();
    }

    void HandleSyringe(InteractableItem item, GameObject hitObject)
    {
        if (item.targetSceneName == "library scene" && !hasCompletedOperatingRoom)
        {
            if (UIManager.Instance != null) UIManager.Instance.ShowMessage("I need to remember the operation first...");
            return;
        }

        if (item.targetSceneName != "Operating RoomScene" && item.targetSceneName != "library scene" && !hasCompletedLibrary)
        {
            if (UIManager.Instance != null) UIManager.Instance.ShowMessage("I need to explore the library first...");
            return;
        }

        hitObject.SetActive(false);
        OnHoverExit();
        FindObjectOfType<TempPlayerMove>()?.SavePlayerState();
        SceneTransitionManager.Instance?.StartTransition(item.targetSceneName);
    }

    IEnumerator AnimateBook(GameObject book, Transform target, bool isPickingUp)
    {
        float duration = 0.4f;
        float elapsed = 0f;
        Vector3 startPos = book.transform.position;
        book.layer = LayerMask.NameToLayer("Ignore Raycast");

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float p = Mathf.SmoothStep(0, 1, elapsed / duration);
            book.transform.position = Vector3.Lerp(startPos, target.position, p);
            book.transform.rotation = Quaternion.Slerp(book.transform.rotation, target.rotation, p);
            yield return null;
        }

        if (isPickingUp)
        {
            book.transform.SetParent(target);
            var bItem = book.GetComponent<InteractableItem>();
            if (bItem.currentOccupantSlot != null) bItem.currentOccupantSlot.isBookSlot = true;
        }
        else
        {
            book.transform.SetParent(null);
            book.layer = LayerMask.NameToLayer("Default");
            BookPuzzleManager.Instance.AddBook(book, book.GetComponent<InteractableItem>(), target.GetComponent<InteractableItem>());
        }
    }

    void TakeFlashDrive(GameObject flashDrive)
    {
        hasFlashDrive = true;
        flashDrive.SetActive(false);
        OnHoverExit();
    }

    void OnHoverEnter(GameObject obj)
    {
        lastHoveredObject = obj;
        if (crosshair != null) crosshair.color = hoverColor;
        InteractableItem item = obj.GetComponent<InteractableItem>();
        if (item != null) UIManager.Instance.ShowMessage(item.hoverMessage);
    }

    void OnHoverExit()
    {
        if (lastHoveredObject != null)
        {
            if (crosshair != null) crosshair.color = normalColor;
            if (UIManager.Instance != null) UIManager.Instance.ClearMessage();
            lastHoveredObject = null;
        }
    }

    IEnumerator ReturnToLabAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.StartTransition("First Scene");
        }
    }
}