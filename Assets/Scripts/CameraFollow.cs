using UnityEngine;

// Octopath Traveler tarzı HD-2D kamera: sabit 3/4 açı, ortografik, oyuncuyu takip eder.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    [Range(35f, 75f)] public float pitch = 28f;   // yukarıdan aşağı eğim
    [Range(-45f, 45f)] public float yaw = 0f;    // hafif yatay 3/4 açı
    public float distance = 15f;
    public float orthSize = 5f;
    public float smooth = 6f;

    void Awake()
    {
        Application.runInBackground = true;
        if (target == null)
        {
            var go = GameObject.Find("Player");
            if (go != null) target = go.transform;
        }
    }

    void Start()
    {
        if (target == null)
        {
            var go = GameObject.Find("Player");
            if (go != null) target = go.transform;
        }
        var cam = GetComponent<Camera>();
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = orthSize;
        }
        Snap();
    }

    void LateUpdate()
    {
        if (target == null) return;
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 forward = rot * Vector3.forward;
        Vector3 focus = target.position + Vector3.up * 0.8f;
        Vector3 desired = focus - forward * distance;
        transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * smooth);
        transform.rotation = rot; // sabit açı: asla kaymaz
    }

    void Snap()
    {
        if (target == null) return;
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + Vector3.up * 0.8f;
        transform.position = focus - (rot * Vector3.forward) * distance;
        transform.rotation = rot;
    }
}
