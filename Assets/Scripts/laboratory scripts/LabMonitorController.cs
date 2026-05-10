using UnityEngine;
using TMPro;

// 2nd pc screen
public class LabMonitorController : MonoBehaviour
{
    [Header("UI Reference")]
    public TMP_Text monitorText;

    void Start()
    {
        UpdateMonitorScreen();
    }

    public void UpdateMonitorScreen()
    {
        if (monitorText == null) return;

        int classroomStatus = PlayerPrefs.GetInt("ClassroomStatus", 0);
        int libraryStatus = PlayerPrefs.GetInt("LibraryStatus", 0);

        if (classroomStatus <= 0 && libraryStatus <= 0)
        {
            monitorText.text = "System Standby...\nAwaiting Memory Data.";
        }
        else if (classroomStatus == -1)
        {
            monitorText.text = "Error: Memory Fragment Lost.\nFind the syringe and retry.";
        }
        else if (classroomStatus == 1 && libraryStatus <= 0)
        {
            monitorText.text = "Memory 1 Restored.\nPassword Part 1: [ 21 ]\n\nAwaiting Memory 2...";
        }
        else if (libraryStatus == -1)
        {
            monitorText.text = "Error: Library Memory Corrupted.\nFind the syringe and retry.";
        }
        else if (libraryStatus == 1)
        {
            monitorText.text = "All Memories Restored.\n\nFull Password:\n[ 2198 ]";
        }
    }
}