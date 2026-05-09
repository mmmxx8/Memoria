using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

public class InteractionScript : MonoBehaviour
{
    public float normalInteractRange = 3.0f;
    public float flashDriveInteractRange = 3.0f;
    public LayerMask interactableLayer;
    public Image crosshair;
    public Color normalColor = Color.blue;
    public Color hoverColor = Color.green;

    [Header("UI To Hide")]
    public GameObject hintCanvas;

    public static bool hasFlashDrive = false;
    private GameObject lastHoveredObject;
    private Camera cam;
    private GameObject currentlyHeldBook = null;

    void Start()
    {
        cam = GetComponentInChildren<Camera>() ?? Camera.main;
        if (crosshair != null) crosshair.color = normalColor;

        if (PlayerPrefs.GetInt("IsFreshGame", 0) == 1)
        {
            InteractableItem[] allItemsToReset = FindObjectsOfType<InteractableItem>(true);
            foreach (InteractableItem item in allItemsToReset)
            {
                if (item.isSyringe) PlayerPrefs.SetInt(item.gameObject.name + "_Consumed", 0);
            }
            PlayerPrefs.SetInt("IsFreshGame", 0);
            PlayerPrefs.Save();
        }

        bool didFinishSurgery = PlayerPrefs.GetInt("SurgeryStatus", 0) == 1;
        int classroomStatus = PlayerPrefs.GetInt("ClassroomStatus", 0);
        bool didFinishLibrary = PlayerPrefs.GetInt("LibraryStatus", 0) == 1;

        InteractableItem[] allItems = FindObjectsOfType<InteractableItem>();
        foreach (InteractableItem item in allItems)
        {
            if (item.isSyringe)
            {
                if (PlayerPrefs.GetInt(item.gameObject.name + "_Consumed", 0) == 1)
                {
                    item.gameObject.SetActive(false);
                    continue;
                }

                if (didFinishLibrary)
                {
                    item.gameObject.SetActive(false);
                    continue;
                }

                if (didFinishSurgery && item.targetSceneName == "Operating RoomScene")
                    item.gameObject.SetActive(false);

                if (classroomStatus != 0 && item.targetSceneName == "classroom")
                    item.gameObject.SetActive(false);

                if (didFinishLibrary && item.targetSceneName == "library scene")
                    item.gameObject.SetActive(false);
            }
        }
    }

    void Update()
    {
        if (cam == null) return;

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

                        PlayerPrefs.SetInt("LibraryStatus", 1);
                        if (item.winCanvas != null)
                        {
                            item.winCanvas.SetActive(true);
                            Cursor.lockState = CursorLockMode.None;
                            Cursor.visible = true;
                        }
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
                    else if (item.isSyringe)
                    {
                        HandleSyringe(item, hitObject);
                    }
                    else if (item.isSafe)
                    {
                        hitObject.GetComponent<SafeController>()?.OpenPasswordUI();
                        Cursor.lockState = CursorLockMode.None;
                        Cursor.visible = true;
                    }
                    else if (item.isFlashDrive)
                    {
                        TakeFlashDrive(hitObject);
                    }
                    else if (!item.isPCCase)
                    {
                        item.OnInteract();
                    }
                }
            }
            else OnHoverExit();
        }
        else OnHoverExit();
    }

    void HandleSyringe(InteractableItem item, GameObject hitObject)
    {
        bool didFinishSurgery = PlayerPrefs.GetInt("SurgeryStatus", 0) == 1;
        int classroomStatus = PlayerPrefs.GetInt("ClassroomStatus", 0);
        bool didFinishLibrary = PlayerPrefs.GetInt("LibraryStatus", 0) == 1;

        if (didFinishLibrary) return;

        string sceneToLoad = item.targetSceneName;

        if (string.IsNullOrEmpty(sceneToLoad))
        {
            if (!didFinishSurgery) sceneToLoad = "Operating RoomScene";
            else if (classroomStatus <= 0) sceneToLoad = "classroom";
            else sceneToLoad = "library scene";
        }

        if (sceneToLoad == "classroom")
        {
            if (!didFinishSurgery)
            {
                if (UIManager.Instance != null) UIManager.Instance.ShowMessage("I need to remember the operation first...");
                return;
            }
        }

        if (sceneToLoad == "library scene")
        {
            if (!didFinishSurgery)
            {
                if (UIManager.Instance != null) UIManager.Instance.ShowMessage("I need to remember the operation first...");
                return;
            }

            if (classroomStatus == 0)
            {
                if (UIManager.Instance != null) UIManager.Instance.ShowMessage("I need to attend the class first...");
                return;
            }

            if (classroomStatus == -1)
            {
                if (UIManager.Instance != null) UIManager.Instance.ShowMessage("Memory incomplete... Retrying class.");
                sceneToLoad = "classroom";
            }
        }

        PlayerPrefs.SetInt(hitObject.name + "_Consumed", 1);
        PlayerPrefs.Save();

        hitObject.SetActive(false);
        OnHoverExit();

        if (hintCanvas != null) hintCanvas.SetActive(false);
        if (LabFlowManager.Instance != null) LabFlowManager.Instance.PlayerPickedSyringe();

        FindObjectOfType<TempPlayerMove>()?.SavePlayerState();

        if (SceneTransitionManager.Instance != null)
            SceneTransitionManager.Instance.StartTransition(sceneToLoad);
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneToLoad);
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