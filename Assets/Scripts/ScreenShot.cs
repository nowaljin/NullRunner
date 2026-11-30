using UnityEngine;

public class ScreenShot : MonoBehaviour
{
    public bool trigger;
    public string fileName = "screen.png";
    public string lastRot = "";
    string path = "C:/Users/student/Desktop/BozkurtIlker/Unity/NullRunner/Logs/screen.png";
    void Start() { Invoke(nameof(Snap), 2.5f); }
    void Update() { if (trigger) { trigger = false; Snap(); } }
    void Snap()
    {
        lastRot = transform.eulerAngles.ToString();
        Debug.Log("[ScreenShot] rot=" + lastRot + " file=" + fileName);
        ScreenCapture.CaptureScreenshot("C:/Users/student/Desktop/BozkurtIlker/Unity/NullRunner/Logs/" + fileName);
        Debug.Log("[ScreenShot] cekildi");
    }
}
