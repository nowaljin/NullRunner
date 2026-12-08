using UnityEngine;
using System.Collections;

public class NatureSetup
{
    [UnityEditor.MenuItem("Tools/NullRunner/Nature Setup")]
    public static void Run()
    {
        var cam = UnityEngine.Camera.main;
        if (cam != null)
        {
            foreach (var mb in cam.GetComponents<UnityEngine.MonoBehaviour>())
                if (mb.GetType().Name == "CameraMovement") mb.enabled = false;
            var cf = cam.GetComponent<CameraFollow>();
            if (cf == null) cf = cam.gameObject.AddComponent<CameraFollow>();
            cf.pitch = 40f; cf.yaw = 0f; cf.distance = 20f; cf.smooth = 6f;
            cf.useOrthographic = true; cf.orthSize = 8f;
            if (cam.GetComponent<CombatHUD>() == null) cam.gameObject.AddComponent<CombatHUD>();
            if (cam.GetComponent<ScreenShot>() == null) cam.gameObject.AddComponent<ScreenShot>();
        }
        var ctrl = UnityEngine.GameObject.Find("Controller");
        if (ctrl != null) ctrl.SetActive(false);
        var terrain = UnityEngine.GameObject.Find("LandTerrain")?.GetComponent<UnityEngine.Terrain>();
        UnityEngine.Vector3 spawn = new UnityEngine.Vector3(170f, 5f, 166f);
        if (terrain != null) spawn.y = terrain.SampleHeight(spawn) + 0.1f;
        var player = UnityEngine.GameObject.Find("Player");
        if (player == null) player = new UnityEngine.GameObject("Player");
        player.transform.position = spawn;
        player.transform.localScale = UnityEngine.Vector3.one;
        var oldRb = player.GetComponent<UnityEngine.Rigidbody>();
        if (oldRb != null) UnityEngine.Object.DestroyImmediate(oldRb);
        var oldSr = player.GetComponent<UnityEngine.SpriteRenderer>();
        if (oldSr != null) UnityEngine.Object.DestroyImmediate(oldSr);
        var cc2 = player.GetComponent<UnityEngine.CharacterController>();
        if (cc2 == null) cc2 = player.AddComponent<UnityEngine.CharacterController>();
        cc2.height = 2.6f; cc2.radius = 0.45f; cc2.center = new UnityEngine.Vector3(0f, 1.3f, 0f);
        cc2.slopeLimit = 45f; cc2.stepOffset = 0.45f; cc2.skinWidth = 0.08f;
        var pivotT = player.transform.Find("SpritePivot");
        if (pivotT == null)
        {
            var po = new UnityEngine.GameObject("SpritePivot");
            po.transform.SetParent(player.transform);
            pivotT = po.transform;
        }
        pivotT.localPosition = UnityEngine.Vector3.zero;
        pivotT.localRotation = UnityEngine.Quaternion.Euler(40f, 0f, 0f);
        pivotT.localScale = UnityEngine.Vector3.one;
        var spriteT = pivotT.Find("Sprite");
        if (spriteT == null)
        {
            var old = player.transform.Find("Sprite");
            if (old != null) { old.SetParent(pivotT); spriteT = old; }
            else
            {
                var so = new UnityEngine.GameObject("Sprite");
                so.transform.SetParent(pivotT);
                spriteT = so.transform;
            }
        }
        spriteT.localPosition = new UnityEngine.Vector3(0f, 1.125f, 0f);
        spriteT.localRotation = UnityEngine.Quaternion.identity;
        spriteT.localScale = new UnityEngine.Vector3(6f, 6f, 6f);
        var sr = spriteT.GetComponent<UnityEngine.SpriteRenderer>();
        if (sr == null) sr = spriteT.gameObject.AddComponent<UnityEngine.SpriteRenderer>();
        var idle = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Sprite>("Assets/NullRunnerMaterials/PlayerIdleDown.asset");
        if (idle != null) sr.sprite = idle;
        sr.sortingOrder = 0;
        var ac = player.GetComponent<AdventurerController>();
        if (ac == null) ac = player.AddComponent<AdventurerController>();
        ac.moveSpeed = 7f; ac.minX = 5f; ac.maxX = 295f; ac.minZ = 5f; ac.maxZ = 295f;
        ac.waterLevel = 15.5f;
        var cc = player.GetComponent<CombatController>();
        if (cc == null) cc = player.AddComponent<CombatController>();
        cc.debugLight = false; cc.debugHeavy = false; cc.debugDodge = false; cc.debugDamage = false; cc.forceUnlock = false;
        var sh = player.GetComponent<Shooter>();
        if (sh == null) sh = player.AddComponent<Shooter>();
        sh.debugFire = false; sh.debugAimEnemy = false;
        var shadowT = player.transform.Find("GroundShadow");
        if (shadowT == null)
        {
            var sho = new UnityEngine.GameObject("GroundShadow");
            sho.transform.SetParent(player.transform);
            shadowT = sho.transform;
        }
        shadowT.localPosition = new UnityEngine.Vector3(0f, 0.05f, 0f);
        shadowT.localRotation = UnityEngine.Quaternion.Euler(65f, 0f, 0f);
        shadowT.localScale = new UnityEngine.Vector3(1.5f, 0.9f, 1f);
        var ssr = shadowT.GetComponent<UnityEngine.SpriteRenderer>();
        if (ssr == null) ssr = shadowT.gameObject.AddComponent<UnityEngine.SpriteRenderer>();
        var shSpr = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Sprite>("Assets/NullRunnerMaterials/ShadowSprite.asset");
        if (shSpr != null) ssr.sprite = shSpr;
        ssr.sortingOrder = -1;
        var enemy = UnityEngine.GameObject.Find("Enemy");
        if (enemy == null) enemy = new UnityEngine.GameObject("Enemy");
        UnityEngine.Vector3 epos = new UnityEngine.Vector3(170f, 5f, 178f);
        if (terrain != null) epos.y = terrain.SampleHeight(epos) + 0.75f;
        enemy.transform.position = epos;
        enemy.transform.localScale = new UnityEngine.Vector3(0.75f, 0.75f, 0.75f);
        if (enemy.GetComponent<UnityEngine.MeshFilter>() == null)
        {
            var mf = enemy.AddComponent<UnityEngine.MeshFilter>();
            mf.sharedMesh = UnityEngine.Resources.GetBuiltinResource<UnityEngine.Mesh>("Capsule.fbx");
        }
        var mr = enemy.GetComponent<UnityEngine.MeshRenderer>();
        if (mr == null) mr = enemy.AddComponent<UnityEngine.MeshRenderer>();
        if (mr.sharedMaterial == null)
        {
            var shader = UnityEngine.Shader.Find("Universal Render Pipeline/Lit");
            var mat = new UnityEngine.Material(shader);
            mr.sharedMaterial = mat;
        }
        mr.sharedMaterial.color = new UnityEngine.Color(0.62f, 0.28f, 0.72f);
        mr.sharedMaterial.EnableKeyword("_EMISSION");
        mr.sharedMaterial.SetColor("_EmissionColor", new UnityEngine.Color(0.45f, 0.12f, 0.5f));
        if (enemy.GetComponent<UnityEngine.CapsuleCollider>() == null) enemy.AddComponent<UnityEngine.CapsuleCollider>();
        var ec = enemy.GetComponent<EnemyController>();
        if (ec == null) ec = enemy.AddComponent<EnemyController>();
        ec.chaseRange = 14f;
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        UnityEngine.Debug.Log("[NatureSetup] done spawn=" + spawn + " enemy=" + epos);
    }

    [UnityEditor.MenuItem("Tools/NullRunner/Fix Camera")]
    public static void FixCamera()
    {
        UnityEngine.Camera cam = UnityEngine.Camera.main;
        if (cam == null || !cam.gameObject.activeInHierarchy)
        {
            var go = new UnityEngine.GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<UnityEngine.Camera>();
            go.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            go.AddComponent<UnityEngine.AudioListener>();
            UnityEngine.Debug.Log("[FixCamera] yeni kamera olusturuldu");
        }
        foreach (var mb in cam.GetComponents<UnityEngine.MonoBehaviour>())
            if (mb.GetType().Name == "CameraMovement") mb.enabled = false;
        var cf = cam.GetComponent<CameraFollow>();
        if (cf == null) cf = cam.gameObject.AddComponent<CameraFollow>();
        cf.pitch = 40f; cf.yaw = 0f; cf.distance = 20f; cf.smooth = 6f;
        cf.useOrthographic = true; cf.orthSize = 8f;
        if (cam.GetComponent<CombatHUD>() == null) cam.gameObject.AddComponent<CombatHUD>();
        if (cam.GetComponent<ScreenShot>() == null) cam.gameObject.AddComponent<ScreenShot>();
        var ctrl = UnityEngine.GameObject.Find("Controller");
        if (ctrl != null) ctrl.SetActive(false);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        UnityEngine.Debug.Log("[FixCamera] done cam=" + cam.name);
    }

    [UnityEditor.MenuItem("Tools/NullRunner/Remove Old City Asset")]
    public static void RemoveOldCity()
    {
        string root = UnityEngine.Application.dataPath;
        string cityDir = root + "/Versatile Studio Assets";
        bool a = false;
        if (System.IO.Directory.Exists(cityDir)) { System.IO.Directory.Delete(cityDir, true); a = true; }
        string cityMeta = cityDir + ".meta";
        if (System.IO.File.Exists(cityMeta)) System.IO.File.Delete(cityMeta);
        string vol = root + "/CityVolumeProfile.asset";
        bool b = false;
        if (System.IO.File.Exists(vol)) { System.IO.File.Delete(vol); b = true; }
        if (System.IO.File.Exists(vol + ".meta")) System.IO.File.Delete(vol + ".meta");
        UnityEditor.AssetDatabase.Refresh();
        UnityEngine.Debug.Log("[RemoveOldCity] city=" + a + " volume=" + b + " exists=" + System.IO.Directory.Exists(cityDir));
    }

    [UnityEditor.MenuItem("Tools/NullRunner/Restore Terrain")]
    public static void RestoreTerrain()
    {
        var land = UnityEngine.GameObject.Find("LandTerrain");
        var water = UnityEngine.GameObject.Find("WaterTerrain");
        if (land != null && land.transform.parent != null)
        {
            var parent = land.transform.parent;
            parent.localPosition = UnityEngine.Vector3.zero;
            parent.localRotation = UnityEngine.Quaternion.identity;
            parent.localScale = UnityEngine.Vector3.one;
        }
        if (land != null)
        {
            land.transform.localPosition = new UnityEngine.Vector3(0f, -1f, 0f);
            land.transform.localRotation = UnityEngine.Quaternion.identity;
            land.transform.localScale = UnityEngine.Vector3.one;
            land.hideFlags |= UnityEngine.HideFlags.NotEditable;
        }
        if (water != null)
        {
            water.transform.localPosition = new UnityEngine.Vector3(-545f, -12f, -851f);
            water.transform.localRotation = UnityEngine.Quaternion.identity;
            water.transform.localScale = UnityEngine.Vector3.one;
            water.hideFlags |= UnityEngine.HideFlags.NotEditable;
        }
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        UnityEngine.Debug.Log("[RestoreTerrain] done");
    }

    [UnityEditor.MenuItem("Tools/NullRunner/Unlock Terrain")]
    public static void UnlockTerrain()
    {
        foreach (var name in new[] { "LandTerrain", "WaterTerrain" })
        {
            var t = UnityEngine.GameObject.Find(name);
            if (t != null) t.hideFlags &= ~UnityEngine.HideFlags.NotEditable;
        }
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        UnityEngine.Debug.Log("[UnlockTerrain] done");
    }

    [UnityEditor.MenuItem("Tools/NullRunner/Test Fire On")]
    public static void TestFireOn()
    {
        var p = UnityEngine.GameObject.Find("Player");
        var sh = p != null ? p.GetComponent<Shooter>() : null;
        if (sh != null) { sh.debugFire = true; sh.debugAimEnemy = true; UnityEngine.Debug.Log("[TestFire] on"); }
    }

    [UnityEditor.MenuItem("Tools/NullRunner/Test Fire Off")]
    public static void TestFireOff()
    {
        var p = UnityEngine.GameObject.Find("Player");
        var sh = p != null ? p.GetComponent<Shooter>() : null;
        if (sh != null) { sh.debugFire = false; sh.debugAimEnemy = false; UnityEngine.Debug.Log("[TestFire] off"); }
    }

    [UnityEditor.MenuItem("Tools/NullRunner/Measure Sprite")]
    public static void MeasureSprite()
    {
        string root = UnityEngine.Application.dataPath + "/Sprites/AdventurerFemale";
        foreach (var path in System.IO.Directory.GetFiles(root, "*.png", System.IO.SearchOption.AllDirectories))
        {
            string name = System.IO.Path.GetFileName(path);
            string low = name.ToLowerInvariant();
            if (!low.Contains("idle") && !low.Contains("walk")) continue;
            var tex = new UnityEngine.Texture2D(2, 2, UnityEngine.TextureFormat.RGBA32, false);
            tex.LoadImage(System.IO.File.ReadAllBytes(path));
            int w = tex.width, h = tex.height;
            int frameW = 48;
            int lowest = h, highest = -1;
            for (int f = 0; f < w / frameW; f++)
            {
                for (int y = 0; y < h; y++)
                {
                    for (int x = f * frameW; x < (f + 1) * frameW; x++)
                    {
                        if (tex.GetPixel(x, y).a > 0.05f)
                        {
                            if (y < lowest) lowest = y;
                            if (y > highest) highest = y;
                            break;
                        }
                    }
                }
            }
            UnityEngine.Debug.Log("[Measure] " + name + " h=" + h + " feetPxFromBottom=" + lowest + " headPxFromBottom=" + highest);
            break;
        }
    }

    [UnityEditor.MenuItem("Tools/NullRunner/Dump Screenshot")]
    public static void DumpScreenshot()
    {
        string src = UnityEngine.Application.dataPath + "/../Logs/screen.png";
        if (!System.IO.File.Exists(src)) { UnityEngine.Debug.Log("[Dump] screen.png yok"); return; }
        var tex = new UnityEngine.Texture2D(2, 2, UnityEngine.TextureFormat.RGBA32, false);
        tex.LoadImage(System.IO.File.ReadAllBytes(src));
        int w = 960, h = 540;
        var rt = UnityEngine.RenderTexture.GetTemporary(w, h);
        UnityEngine.Graphics.Blit(tex, rt);
        var prev = UnityEngine.RenderTexture.active;
        UnityEngine.RenderTexture.active = rt;
        var small = new UnityEngine.Texture2D(w, h, UnityEngine.TextureFormat.RGB24, false);
        small.ReadPixels(new UnityEngine.Rect(0, 0, w, h), 0, 0);
        small.Apply();
        UnityEngine.RenderTexture.active = prev;
        UnityEngine.RenderTexture.ReleaseTemporary(rt);
        byte[] jpg = small.EncodeToJPG(78);
        string dir = UnityEngine.Application.dataPath + "/Captures";
        if (!System.IO.Directory.Exists(dir)) System.IO.Directory.CreateDirectory(dir);
        System.IO.File.WriteAllText(dir + "/screen.txt", System.Convert.ToBase64String(jpg));
        UnityEditor.AssetDatabase.Refresh();
        UnityEngine.Debug.Log("[Dump] yazildi bytes=" + jpg.Length);
    }

    [UnityEditor.MenuItem("Tools/NullRunner/Dump Crop")]
    public static void DumpCrop()
    {
        string src = UnityEngine.Application.dataPath + "/../Logs/screen.png";
        if (!System.IO.File.Exists(src)) { UnityEngine.Debug.Log("[Dump] screen.png yok"); return; }
        var tex = new UnityEngine.Texture2D(2, 2, UnityEngine.TextureFormat.RGBA32, false);
        tex.LoadImage(System.IO.File.ReadAllBytes(src));
        int cw = 640, ch = 400;
        int x0 = (tex.width - cw) / 2, y0 = (tex.height - ch) / 2;
        var crop = new UnityEngine.Texture2D(cw, ch, UnityEngine.TextureFormat.RGB24, false);
        crop.SetPixels(tex.GetPixels(x0, y0, cw, ch));
        crop.Apply();
        byte[] jpg = crop.EncodeToJPG(92);
        string dir = UnityEngine.Application.dataPath + "/Captures";
        if (!System.IO.Directory.Exists(dir)) System.IO.Directory.CreateDirectory(dir);
        System.IO.File.WriteAllText(dir + "/crop.txt", System.Convert.ToBase64String(jpg));
        UnityEditor.AssetDatabase.Refresh();
        UnityEngine.Debug.Log("[Dump] crop yazildi src=" + tex.width + "x" + tex.height + " bytes=" + jpg.Length);
    }

    [UnityEditor.MenuItem("Tools/NullRunner/Fix Post")]
    public static void FixPost()
    {
        int found = 0;
        foreach (var vol in UnityEngine.Object.FindObjectsByType<UnityEngine.Rendering.Volume>(UnityEngine.FindObjectsInactive.Include))
        {
            var prof = vol.sharedProfile != null ? vol.sharedProfile : vol.profile;
            if (prof == null) continue;
            foreach (var comp in prof.components)
            {
                string n = comp.GetType().Name;
                if (n == "DepthOfField" || n == "MotionBlur")
                {
                    comp.active = false;
                    found++;
                    UnityEngine.Debug.Log("[FixPost] kapatildi: " + n);
                }
            }
            UnityEditor.EditorUtility.SetDirty(prof);
        }
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        UnityEngine.Debug.Log("[FixPost] done found=" + found);
    }

    [UnityEditor.MenuItem("Tools/NullRunner/List Post")]
    public static void ListPost()
    {
        foreach (var vol in UnityEngine.Object.FindObjectsByType<UnityEngine.Rendering.Volume>(UnityEngine.FindObjectsInactive.Include))
        {
            var prof = vol.sharedProfile != null ? vol.sharedProfile : vol.profile;
            if (prof == null) continue;
            foreach (var comp in prof.components)
                UnityEngine.Debug.Log("[Post] " + comp.GetType().Name + " active=" + comp.active);
        }
    }

    [UnityEditor.MenuItem("Tools/NullRunner/Fix Water")]
    public static void FixWater()
    {
        string matPath = "Assets/NullRunnerMaterials/WaterOrtho.mat";
        UnityEditor.AssetDatabase.DeleteAsset(matPath);
        var shader = UnityEngine.Shader.Find("Sprites/Default");
        var mat = new UnityEngine.Material(shader);
        mat.color = new UnityEngine.Color(0.16f, 0.42f, 0.47f, 0.82f);
        mat.renderQueue = 3000;
        UnityEditor.AssetDatabase.CreateAsset(mat, matPath);
        int n = 0;
        var water = UnityEngine.GameObject.Find("Water");
        if (water != null)
        {
            foreach (var r in water.GetComponentsInChildren<UnityEngine.MeshRenderer>(true))
            {
                r.sharedMaterial = mat;
                n++;
                UnityEngine.Debug.Log("[FixWater] " + r.gameObject.name);
            }
        }
        UnityEditor.EditorUtility.SetDirty(mat);
        UnityEditor.AssetDatabase.SaveAssets();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        UnityEngine.Debug.Log("[FixWater] done n=" + n + " shader=" + mat.shader.name + " color=" + mat.color);
    }

    [UnityEditor.MenuItem("Tools/NullRunner/Teleport Lake")]
    public static void TeleportLake()
    {
        var terrain = UnityEngine.GameObject.Find("LandTerrain")?.GetComponent<UnityEngine.Terrain>();
        var p = UnityEngine.GameObject.Find("Player");
        if (p == null || terrain == null) return;
        var pos = new UnityEngine.Vector3(148f, 5f, 168f);
        pos.y = terrain.SampleHeight(pos) + 0.5f;
        p.transform.position = pos;
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        UnityEngine.Debug.Log("[Teleport] lake " + pos);
    }

    [UnityEditor.MenuItem("Tools/NullRunner/Test Walk On")]
    public static void TestWalkOn()
    {
        var p = UnityEngine.GameObject.Find("Player");
        var ac = p != null ? p.GetComponent<AdventurerController>() : null;
        if (ac != null) { ac.debugWalk = true; UnityEngine.Debug.Log("[TestWalk] on"); }
    }

    [UnityEditor.MenuItem("Tools/NullRunner/Test Walk Off")]
    public static void TestWalkOff()
    {
        var p = UnityEngine.GameObject.Find("Player");
        var ac = p != null ? p.GetComponent<AdventurerController>() : null;
        if (ac != null) { ac.debugWalk = false; UnityEngine.Debug.Log("[TestWalk] off"); }
    }



    [UnityEditor.MenuItem("Tools/NullRunner/List Sprites")]
    public static void ListSprites()
    {
        foreach (var sr in UnityEngine.Object.FindObjectsByType<UnityEngine.SpriteRenderer>(UnityEngine.FindObjectsInactive.Include))
        {
            var go = sr.gameObject;
            string path = go.name;
            var t = go.transform.parent;
            while (t != null) { path = t.name + "/" + path; t = t.parent; }
            UnityEngine.Debug.Log("[Sprites] " + path + " active=" + go.activeInHierarchy + " scale=" + go.transform.lossyScale.ToString("F1") + " sprite=" + (sr.sprite != null ? sr.sprite.name : "null") + " pos=" + go.transform.position.ToString("F1"));
        }
    }


    [UnityEditor.MenuItem("Tools/NullRunner/Fix Textures")]
    public static void FixTextures()
    {
        // 1) Karakter dokusu: Point filtre + sikistirmasiz (Scene gorunumunde de keskin)
        var idle = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Sprite>("Assets/NullRunnerMaterials/PlayerIdleDown.asset");
        if (idle != null && idle.texture != null)
        {
            string p = UnityEditor.AssetDatabase.GetAssetPath(idle.texture);
            var imp = UnityEditor.AssetImporter.GetAtPath(p) as UnityEditor.TextureImporter;
            if (imp != null)
            {
                imp.filterMode = UnityEngine.FilterMode.Point;
                imp.textureCompression = UnityEditor.TextureImporterCompression.Uncompressed;
                imp.mipmapEnabled = false;
                imp.SaveAndReimport();
                UnityEngine.Debug.Log("[FixTex] idle dokusu: " + p);
            }
        }
        // 2) Elips golge dokusu olustur ve ata (karakter sekilli golge sprite'i kalkiyor)
        int sw = 64, sh = 32;
        var tex = new UnityEngine.Texture2D(sw, sh, UnityEngine.TextureFormat.RGBA32, false);
        for (int yy = 0; yy < sh; yy++)
            for (int xx = 0; xx < sw; xx++)
            {
                float dx = (xx - sw / 2f) / (sw / 2f);
                float dy = (yy - sh / 2f) / (sh / 2f);
                float d = UnityEngine.Mathf.Sqrt(dx * dx + dy * dy);
                float a = UnityEngine.Mathf.Clamp01(1f - d);
                tex.SetPixel(xx, yy, new UnityEngine.Color(0f, 0f, 0f, a * a * 0.55f));
            }
        tex.Apply();
        string pngPath = UnityEngine.Application.dataPath + "/NullRunnerMaterials/EllipseShadow.png";
        System.IO.File.WriteAllBytes(pngPath, tex.EncodeToPNG());
        UnityEditor.AssetDatabase.Refresh();
        var imp2 = UnityEditor.AssetImporter.GetAtPath("Assets/NullRunnerMaterials/EllipseShadow.png") as UnityEditor.TextureImporter;
        if (imp2 != null)
        {
            imp2.textureType = UnityEditor.TextureImporterType.Sprite;
            imp2.filterMode = UnityEngine.FilterMode.Bilinear;
            imp2.SaveAndReimport();
        }
        var shadowSpr = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Sprite>("Assets/NullRunnerMaterials/EllipseShadow.png");
        var player = UnityEngine.GameObject.Find("Player");
        var shadowT = player != null ? player.transform.Find("GroundShadow") : null;
        if (shadowT != null && shadowSpr != null)
        {
            var ssr = shadowT.GetComponent<UnityEngine.SpriteRenderer>();
            if (ssr != null) ssr.sprite = shadowSpr;
        }
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        UnityEngine.Debug.Log("[FixTex] done shadow=" + (shadowSpr != null));
    }
}







