using UnityEditor;
using UnityEngine;
using System.Text;

public class DiagCol : MonoBehaviour
{
    [MenuItem("Tools/Diag Col")]
    static void Run()
    {
        int total=0, trig=0, noCol=0;
        var sb = new StringBuilder();
        foreach (var t in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            string nm = t.name.ToLowerInvariant();
            if (nm.Contains("tree")||nm.Contains("rock")||nm.Contains("bush")||nm.Contains("stone")||nm.Contains("wall")||nm.Contains("fir")||nm.Contains("branch")||nm.Contains("dead"))
            {
                total++;
                var cols = t.GetComponentsInChildren<Collider>();
                if (cols.Length==0) { noCol++; if (sb.Length<600) sb.Append(t.name).Append("[NO-COL] "); }
                else {
                    bool anyTrig=false; string types="";
                    foreach (var c in cols) { if (c.isTrigger) anyTrig=true; types += c.GetType().Name + "(tr=" + c.isTrigger + ") "; }
                    if (anyTrig) trig++;
                    if (sb.Length<600) sb.Append(t.name).Append("[").Append(types).Append("] ");
                }
            }
        }
        Debug.Log("[DIAGCOL] total=" + total + " withTrigger=" + trig + " noCollider=" + noCol);
        Debug.Log("[DIAGCOL] sample: " + sb);
    }
}
