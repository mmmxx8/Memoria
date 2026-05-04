using UnityEngine;
using System.Collections;

public class PickUpScript : MonoBehaviour
{
    public Transform holdPoint;
    public Transform destinationPoint;
    public float travelSpeed = 5f;
    private bool isMoving = false;

    public void GrabBook()
    {
        if (!isMoving) StartCoroutine(MoveBook(holdPoint, true));
    }

    public void PlaceBook()
    {
        if (!isMoving) StartCoroutine(MoveBook(destinationPoint, false));
    }

    IEnumerator MoveBook(Transform target, bool keepAsChild)
    {
        isMoving = true;

        // If grabbing, parent it to the camera so it moves with the player
        if (keepAsChild) transform.SetParent(target);
        else transform.SetParent(null);

        while (Vector3.Distance(transform.position, target.position) > 0.01f)
        {
            transform.position = Vector3.Lerp(transform.position, target.position, Time.deltaTime * travelSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, target.rotation, Time.deltaTime * travelSpeed);
            yield return null;
        }

        transform.position = target.position;
        transform.rotation = target.rotation;
        isMoving = false;
    }
}