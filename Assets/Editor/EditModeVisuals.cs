using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class EditModeVisuals
{
    const string MatDir = "Assets/NullRunnerMaterials";

    [MenuItem("Tools/NullRunner/Apply Edit-Mode Visuals")]
    public static void Apply()
    {
        PlayerSettings.runInBackground = true;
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
            float pitch = 28f, yaw = 0f, dist = 18f;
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

        BuildMap();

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

    // Genisletilmis cyberpunk haritasi: ana cadde + meydan + bina siralari + neon.
    static void BuildMap()
    {
        Material building = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/M_Building.mat");
        Material wall = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/M_Wall.mat");
        Material cyan = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/M_NeonCyan.mat");
        Material magenta = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/M_NeonMagenta.mat");

        // Zemini buyut (eski 60x60 -> 140x140)
        var g3 = GameObject.Find("Ground3D");
        if (g3 != null) { g3.transform.localScale = new Vector3(14f, 1f, 14f); EditorUtility.SetDirty(g3.transform); }
        var gs = GameObject.Find("Ground");
        if (gs != null) { gs.transform.localScale = new Vector3(9f, 9f, 1f); EditorUtility.SetDirty(gs.transform); }

        // Ana cadde: z = -30 .. 60, x = -5..5. Bina siralari iki yanda.
        float[] zs = { -24f, -14f, -4f, 6f, 16f, 26f, 36f, 46f, 56f };
        for (int i = 0; i < zs.Length; i++)
        {
            float z = zs[i];
            float hL = 9f + (i % 3) * 4f;
            float hR = 11f + ((i + 1) % 3) * 5f;
            Block("Building_L" + (i + 3), new Vector3(-11f - (i % 2) * 3f, hL * 0.5f, z), new Vector3(7f, hL, 8f), building);
            Block("Building_R" + (i + 3), new Vector3(11f + (i % 2) * 3f, hR * 0.5f, z), new Vector3(7f, hR, 8f), building);
        }

        // Meydan: z = 26..46, x = -10..10 (acik alan). Yan binalar disari kaydirildi.
        Block("Plaza_Center", new Vector3(0f, 0.12f, 36f), new Vector3(16f, 0.25f, 16f), wall);
        Block("Plaza_Pillar_L", new Vector3(-7f, 2.2f, 36f), new Vector3(1.2f, 4.4f, 1.2f), wall);
        Block("Plaza_Pillar_R", new Vector3(7f, 2.2f, 36f), new Vector3(1.2f, 4.4f, 1.2f), wall);
        Block("Plaza_Sign", new Vector3(0f, 3f, 28f), new Vector3(5f, 1.6f, 0.4f), cyan);

        // Sinir duvarlari
        Block("Wall_Back", new Vector3(0f, 6f, 64f), new Vector3(70f, 12f, 1f), wall);
        Block("Wall_Front", new Vector3(0f, 6f, -34f), new Vector3(70f, 12f, 1f), wall);
        Block("Wall_Left", new Vector3(-30f, 6f, 15f), new Vector3(1f, 12f, 100f), wall);
        Block("Wall_Right", new Vector3(30f, 6f, 15f), new Vector3(1f, 12f, 100f), wall);

        // Neon seritler: cadde kenarlari ve meydan
        for (int i = 0; i < 9; i++)
        {
            float z = -28f + i * 10f;
            Block("NeonEdge_L" + i, new Vector3(-5.2f, 0.12f, z), new Vector3(0.22f, 0.22f, 9f), cyan);
            Block("NeonEdge_R" + i, new Vector3(5.2f, 0.12f, z), new Vector3(0.22f, 0.22f, 9f), magenta);
        }
        Block("Plaza_Neon_L", new Vector3(-9f, 0.12f, 36f), new Vector3(0.25f, 0.25f, 18f), cyan);
        Block("Plaza_Neon_R", new Vector3(9f, 0.12f, 36f), new Vector3(0.25f, 0.25f, 18f), magenta);

        // Sokak lambalari /-prop'lar
        for (int i = 0; i < 6; i++)
        {
            float z = -20f + i * 14f;
            Block("Lamp_L" + i, new Vector3(-6.2f, 1.6f, z), new Vector3(0.35f, 3.2f, 0.35f), wall);
            Block("Lamp_R" + i, new Vector3(6.2f, 1.6f, z), new Vector3(0.35f, 3.2f, 0.35f), wall);
            Block("Crate_L" + i, new Vector3(-8f, 0.5f, z + 4f), new Vector3(1.2f, 1f, 1.2f), building);
            Block("Crate_R" + i, new Vector3(8f, 0.5f, z - 3f), new Vector3(1.2f, 1f, 1.2f), building);
        }

        PointLight("StreetLight_L0", new Vector3(-6f, 4f, -6f), new Color(0.15f, 0.95f, 1f));
        PointLight("StreetLight_R0", new Vector3(6f, 4f, 8f), new Color(1f, 0.15f, 0.7f));
        PointLight("StreetLight_L1", new Vector3(-7f, 4f, 26f), new Color(0.15f, 0.95f, 1f));
        PointLight("StreetLight_R1", new Vector3(7f, 4f, 46f), new Color(1f, 0.15f, 0.7f));
        PointLight("PlazaLight", new Vector3(0f, 6f, 36f), new Color(0.5f, 0.4f, 1f));

        Debug.Log("[EditModeVisuals] harita genisletildi: cadde + meydan + 18 bina + neon");
    }

    static void Block(string name, Vector3 pos, Vector3 scale, Material mat)
    {
        var go = GameObject.Find(name);
        if (go == null)
        {
            go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            var col = go.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
        }
        go.transform.position = pos;
        go.transform.localScale = scale;
        var r = go.GetComponent<Renderer>();
        if (r != null && mat != null) { r.sharedMaterial = mat; EditorUtility.SetDirty(r); }
        EditorUtility.SetDirty(go.transform);
    }

    static void PointLight(string name, Vector3 pos, Color color)
    {
        var go = GameObject.Find(name);
        if (go == null) { go = new GameObject(name); var l = go.AddComponent<Light>(); l.type = LightType.Point; l.intensity = 6f; l.range = 26f; }
        go.transform.position = pos;
        var light = go.GetComponent<Light>();
        if (light != null) { light.color = color; EditorUtility.SetDirty(light); }
    }

    [MenuItem("Tools/NullRunner/Focus Game View")]
    public static void FocusGame()
    {
        var t = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
        if (t != null)
        {
            var w = EditorWindow.GetWindow(t);
            w.Focus();
            Debug.Log("[EditModeVisuals] Game view focuslandi");
        }
    }

}
