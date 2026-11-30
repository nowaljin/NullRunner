using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class EditModeVisuals
{
    const string MatDir = "Assets/NullRunnerMaterials";

    [MenuItem("Tools/NullRunner/Apply Edit-Mode Visuals")]
    public static void Apply()
    {
        if (!AssetDatabase.IsValidFolder(MatDir)) AssetDatabase.CreateFolder("Assets", "NullRunnerMaterials");
        System.IO.Directory.CreateDirectory(MatDir);
        AssetDatabase.Refresh();

        Material building = MakeMat("M_Building", new Color(0.07f, 0.07f, 0.13f), false);
        Material wall = MakeMat("M_Wall", new Color(0.14f, 0.10f, 0.22f), false);
        Material cyan = MakeMat("M_NeonCyan", new Color(0.15f, 0.95f, 1f), true);
        Material magenta = MakeMat("M_NeonMagenta", new Color(1f, 0.15f, 0.7f), true);
        Material enemy = MakeMat("M_Enemy", new Color(0.55f, 0.20f, 0.60f), false);
        Material ground = MakeMat("M_Ground3D", new Color(0.12f, 0.10f, 0.18f), false);

        AssignMesh("Building_L1", building); AssignMesh("Building_R1", building);
        AssignMesh("Building_L2", building); AssignMesh("Building_R2", building);
        AssignMesh("Wall_Back", wall); AssignMesh("Wall_Left", wall); AssignMesh("Wall_Right", wall);
        AssignMesh("Neon_L", cyan); AssignMesh("Neon_R", magenta);
        AssignMesh("Enemy", enemy); AssignMesh("Ground3D", ground);

        CreatePersistentShadow();

        var playerIdle = MakeSpriteAsset("PlayerIdleDown", "Assets/Sprites/AdventurerFemale/Idle/Idle_Down.png", 64f, 48, 64);
        if (playerIdle != null) AssignSprite("Player", playerIdle, 100);
        var groundTile = MakeSpriteAsset("GroundTile", "Assets/Sprites/Ground.png", 16f, 0, 0);
        if (groundTile != null) AssignSprite("Ground", groundTile, -1);

        var cam = GameObject.Find("Main Camera");
        var player = GameObject.Find("Player");
        if (cam != null && player != null)
        {
            float pitch = 50f, yaw = 0f, dist = 18f;
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focus = player.transform.position + Vector3.up * 0.8f;
            cam.transform.position = focus - (rot * Vector3.forward) * dist;
            cam.transform.rotation = rot;
            var camComp = cam.GetComponent<Camera>();
            if (camComp != null)
            {
                camComp.orthographic = true;
                camComp.orthographicSize = 4f;
                EditorUtility.SetDirty(camComp);
            }
            EditorUtility.SetDirty(cam.transform);
        }

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[EditModeVisuals] uygulandi: materyaller + golge + kamera");
    }

    static Material MakeMat(string name, Color color, bool emissive)
    {
        string path = MatDir + "/" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.color = color;
        mat.SetColor("_BaseColor", color);
        if (emissive)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 2f);
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static void AssignMesh(string objectName, Material mat)
    {
        var go = GameObject.Find(objectName);
        if (go == null) { Debug.LogWarning("[EditModeVisuals] bulunamadi: " + objectName); return; }
        var r = go.GetComponent<Renderer>();
        if (r == null) { Debug.LogWarning("[EditModeVisuals] Renderer yok: " + objectName); return; }
        r.sharedMaterial = mat;
        EditorUtility.SetDirty(r);
    }

    static void CreatePersistentShadow()
    {
        string texPath = "Assets/Sprites/AdventurerFemale/Shadow.png";
        string spPath = MatDir + "/ShadowSprite.asset";
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
        if (tex == null) { Debug.LogWarning("[EditModeVisuals] Shadow.png yok"); return; }
        var spr = AssetDatabase.LoadAssetAtPath<Sprite>(spPath);
        if (spr == null)
        {
            spr = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 64f);
            spr.name = "ShadowSprite";
            AssetDatabase.CreateAsset(spr, spPath);
        }
        var player = GameObject.Find("Player");
        if (player == null) return;
        var sh = player.transform.Find("GroundShadow");
        if (sh == null)
        {
            var go = new GameObject("GroundShadow");
            go.transform.SetParent(player.transform, false);
            go.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            sh = go.transform;
        }
        var sr = sh.GetComponent<SpriteRenderer>();
        if (sr == null) sr = sh.gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = spr;
        sr.color = new Color(0f, 0f, 0f, 0.45f);
        sr.sortingOrder = 99;
        EditorUtility.SetDirty(sr);
    }
    static Sprite MakeSpriteAsset(string name, string texPath, float ppu, int frameWidth, int frameHeight)
    {
        string path = MatDir + "/" + name + ".asset";
        var spr = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (spr != null) return spr;
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
        if (tex == null) { Debug.LogWarning("[EditModeVisuals] texture yok: " + texPath); return null; }
        Rect r = frameWidth > 0 ? new Rect(0, 0, frameWidth, frameHeight) : new Rect(0, 0, tex.width, tex.height);
        spr = Sprite.Create(tex, r, new Vector2(0.5f, 0.5f), ppu);
        spr.name = name;
        AssetDatabase.CreateAsset(spr, path);
        return spr;
    }

    static void AssignSprite(string objectName, Sprite sprite, int order)
    {
        var go = GameObject.Find(objectName);
        if (go == null) return;
        var sr = go.GetComponent<SpriteRenderer>();
        if (sr == null) return;
        sr.sprite = sprite;
        sr.sortingOrder = order;
        EditorUtility.SetDirty(sr);
    }

}
