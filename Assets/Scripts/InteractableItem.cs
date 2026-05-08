using UnityEngine;

public class InteractableItem : MonoBehaviour
{
    [TextArea]
    public string hoverMessage = "Place message here...";

    [Header("Object Identity")]
    public bool isTubes = false;
    public bool isMicroscope = false;
    public bool isSafe = false;
    public bool isFlashDrive = false;
    public bool isPCCase = false;
    public bool isSyringe = false;
    public bool isRadio = false;
    public bool isBook = false;
    public bool isBookSlot = false;
    public bool isPrizeBook = false;
    public bool isBoard = false;

    [HideInInspector]
    public InteractableItem currentOccupantSlot;

    [Header("References")]
    public RadioInteractable radioScript;
    public ClassRoomClue boardClueScript;

    [Header("Syringe Settings")]
    public string targetSceneName = "Operating RoomScene";
    public bool isLibrarySyringe = false;

    [Header("Book Reset Settings")]
    public Vector3 originalPosition;
    public Quaternion originalRotation;

    [Header("Win Item Settings")] 
    public GameObject winCanvas;

    void Awake()
    {
        if (isBook)
        {
            originalPosition = transform.position;
            originalRotation = transform.rotation;
        }
    }

    public void OnInteract()
    {
        if (isTubes)
        {
            LabFlowManager.Instance.PlayerReachedTubes();
        }

        if (isMicroscope)
        {
            Debug.Log("Microscope logic triggered!");
        }

        if (isRadio && radioScript != null)
        {
            radioScript.ToggleRadio();
        }
    }
}