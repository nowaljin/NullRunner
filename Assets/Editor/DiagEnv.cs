using UnityEditor;
using UnityEngine;
using System.Text;

public class DiagEnv : MonoBehaviour
{
    [MenuItem("Tools/Diag Env")]
    static void Run()
    {
        var p = GameObject.Find("Player");
        var sr = p != null ? p.GetComponentInChildren<SpriteRenderer>() : null;
        Debug.Log("[DIAGENV] playerSr=" + (sr!=null)
            + " sprite=" + (sr!=null&&sr.sprite!=null? sr.sprite.name : "NULL")
            + " mat=" + (sr!=null&&sr.material!=null? sr.material.shader.name : "NULL")
            + " col=" + (sr? sr.color : Color.white));
        int total=0, withCol=0;
        var sb = new StringBuilder();
        foreach (var t in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            string nm = t.name.ToLowerInvariant();
            if (nm.Contains("tree")||nm.Contains("rock")||nm.Contains("bush")||nm.Contains("stone")||nm.Contains("wall")||nm.Contains("fir")||nm.Contains("branch")||nm.Contains("dead"))
            {
                total++;
                var cols = t.GetComponentsInChildren<Collider>();
                if (cols.Length>0) { withCol++; if (sb.Length<500) sb.Append(t.name).Append("=[").Append(cols.Length).Append("] "); }
                else if (sb.Length<500) sb.Append(t.name).Append("[NO-COLL] ");
            }
        }
        Debug.Log("[DIAGENV] envMatch total=" + total + " withCollider=" + withCol + " :: " + sb);
        foreach (var terr in Object.FindObjectsByType<Terrain>(FindObjectsSortMode.None))
            Debug.Log("[DIAGENV] TERRAIN " + terr.name + " collider=" + (terr.GetComponent<Collider>()!=null));
    }
}
