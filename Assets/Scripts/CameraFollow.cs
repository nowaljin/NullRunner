using UnityEngine;

// Octopath Traveler tarzı HD-2D kamera: sabit 3/4 açı, ortografik, oyuncuyu takip eder.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    [Range(35f, 75f)] public float pitch = 28f;
    [Range(-45f, 45f)] public float yaw = 0f;
    public float distance = 15f;
    public float orthSize = 5f;
    public float smooth = 6f;
    // Perspektif (uzun lens) su shader'lariyla uyumlu; ortografik bazi shader'lari bozar.
    public bool useOrthographic = false;
    public float fov = 35f;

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
            cam.orthographic = useOrthographic;
            if (useOrthographic) cam.orthographicSize = orthSize;
            else cam.fieldOfView = fov;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 600f;
        }
        Snap();
    }

    void LateUpdate()
    {
        if (target == null) return;
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 forward = rot * Vector3.forward;
        Vector3 focus = target.position + Vector3.up * 1.2f;
        Vector3 desired = focus - forward * distance;
        transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * smooth);
        transform.rotation = rot;
    }


    void Snap()
    {
        if (target == null) return;
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + Vector3.up * 1.2f;
        transform.position = focus - (rot * Vector3.forward) * distance;
        transform.rotation = rot;
    }

}

