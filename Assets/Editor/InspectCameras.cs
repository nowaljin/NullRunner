using UnityEditor;
using UnityEngine;

public class InspectCameras : MonoBehaviour
{
    [MenuItem("Tools/Inspect Cameras")]
    static void Run()
    {
        foreach (Camera cam in Camera.allCameras)
        {
            var go = cam.gameObject;
            var cf = go.GetComponent<CameraFollow>();
            Debug.Log($"[INSPECT] cam id={cam.GetEntityId()} go={go.name} active={go.activeInHierarchy} enabled={cam.enabled} orth={cam.orthographic} size={cam.orthographicSize} fov={cam.fieldOfView} pos={cam.transform.position} target={(cf!=null && cf.target!=null ? cf.target.name+"@"+cf.target.position : "NULL")} pitch={(cf!=null?cf.pitch:-1)} dist={(cf!=null?cf.distance:-1)} orthoSize={(cf!=null?cf.orthSize:-1)} useOrtho={(cf!=null?cf.useOrthographic:-1)}");
        }
    }
}
