using UnityEngine;

public class DebugWalk : MonoBehaviour
{
    public bool walk;
    public Vector2 dir = new Vector2(0f, 1f);
    float t;
    void Update()
    {
        if (!walk) return;
        var rb = GetComponent<Rigidbody>();
        if (rb != null) rb.linearVelocity = new Vector3(dir.x * 4f, 0f, dir.y * 4f);
        t += Time.deltaTime;
        if (t > 0.5f) { t = 0f; Debug.Log("[WalkTest] pos=" + transform.position.ToString("F2")); }
    }
}
