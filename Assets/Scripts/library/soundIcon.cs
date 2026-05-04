using UnityEngine;

public class soundIcon : MonoBehaviour
{
    void Update()
    {
        // This makes the icon always face the player's camera
        if (Camera.main != null)
        {
            transform.LookAt(Camera.main.transform);
        }
    }
}