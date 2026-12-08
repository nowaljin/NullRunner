using UnityEditor;
using UnityEngine;

public class DiagCam : MonoBehaviour
{
    [MenuItem("Tools/Diag Demo Player")]
    static void Run()
    {
        var p = GameObject.Find("Player");
        if (p == null) { Debug.LogError("[DIAG] Player yok"); return; }
        var sr = p.GetComponentInChildren<SpriteRenderer>();
        Debug.Log($"[DIAG] player pos={p.transform.position} sr={(sr!=null?sr.sprite!=null?sr.sprite.name:"NULL":"NULL")} mat={(sr!=null&&sr.sharedMaterial!=null?sr.sharedMaterial.shader.name:"NULL")} order={(sr!=null?sr.sortingOrder:-999)}");
        // Tüm Player objeleri
        foreach (var go in GameObject.FindGameObjectsWithTag("Player"))
            Debug.Log($"[DIAG] tagged Player: {go.name} id={go.GetEntityId()} pos={go.transform.position} sr={(go.GetComponentInChildren<SpriteRenderer>()!=null&&go.GetComponentInChildren<SpriteRenderer>().sprite!=null?go.GetComponentInChildren<SpriteRenderer>().sprite.name:"NULL")}");
        // Koyu renkli MeshRenderer'ları bul (siyah blok)
        foreach (var mr in FindObjectsOfType<MeshRenderer>())
        {
            var col = mr.sharedMaterial!=null ? mr.sharedMaterial.color : Color.white;
            if (col.r<0.15f && col.g<0.15f && col.b<0.2f)
                Debug.Log($"[DIAG] dark mesh: {mr.gameObject.name} pos={mr.transform.position} mat={(mr.sharedMaterial!=null?mr.sharedMaterial.name:"NULL")} color={col}");
        }
    }
}
