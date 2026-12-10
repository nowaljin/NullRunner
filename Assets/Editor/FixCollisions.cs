using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;

public class FixCollisions : MonoBehaviour
{
    [MenuItem("Tools/Fix Collisions")]
    static void Run()
    {
        var p = GameObject.Find("Player");
        bool removed = false;
        if (p != null)
        {
            var rb = p.GetComponent<Rigidbody>();
            if (rb != null) { Object.DestroyImmediate(rb); removed = true; }
        }
        int disabled = 0;
        foreach (var t in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            string nm = t.name.ToLowerInvariant();
            if (nm.Contains("tree")||nm.Contains("rock")||nm.Contains("bush")||nm.Contains("stone")||nm.Contains("wall")||nm.Contains("fir")||nm.Contains("branch")||nm.Contains("dead"))
            {
                foreach (var c in t.GetComponentsInChildren<Collider>())
                    if (c.isTrigger) { c.isTrigger = false; disabled++; }
            }
        }
        Debug.Log("[FIXCOL] RigidbodyRemoved=" + removed + " triggersDisabled=" + disabled);
        EditorSceneManager.SaveOpenScenes();
    }
}
