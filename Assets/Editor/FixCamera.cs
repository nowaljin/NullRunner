using UnityEditor;
using UnityEngine;

public class FixCamera : MonoBehaviour
{
    [MenuItem("Tools/Fix Demo Camera")]
    static void Run()
    {
        var player = GameObject.Find("Player");
        if (player == null) { Debug.LogError("[FIX] Player yok"); return; }
        int fixedCount = 0;
        foreach (Camera cam in Camera.allCameras)
        {
            if (!cam.gameObject.activeInHierarchy) continue;
            var cf = cam.GetComponent<CameraFollow>();
            if (cf == null) continue;
            cf.enabled = true;
            cf.target = player.transform;
            var rot = Quaternion.Euler(cf.pitch, cf.yaw, 0f);
            Vector3 focus = player.transform.position + Vector3.up * 1.2f;
            cam.transform.position = focus - (rot * Vector3.forward) * cf.distance;
            cam.transform.rotation = rot;
            cam.orthographic = cf.useOrthographic;
            if (cf.useOrthographic) cam.orthographicSize = cf.orthSize; else cam.fieldOfView = cf.fov;
            fixedCount++;
            Debug.Log($"[FIX] cam enabled={cf.enabled} target={(cf.target!=null?cf.target.name:"NULL")} player={player.transform.position} camPos={cam.transform.position} orth={cam.orthographic} size={cam.orthographicSize}");
        }
        Debug.Log($"[FIX] fixed {fixedCount} camera(s)");
    }
}
