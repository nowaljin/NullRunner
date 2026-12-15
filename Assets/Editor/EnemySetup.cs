using UnityEngine;
using UnityEditor;

public static class EnemySetup
{

    [MenuItem("Tools/Setup Enemies")]
    public static void Setup()
    {
        string[] names = { "Enemy_Goblin", "Enemy_Slime", "Enemy_Wolf", "Enemy_Mushroom" };
        Color[] colors = { new Color(0.3f,0.8f,0.3f), new Color(0.3f,0.6f,1f), new Color(0.5f,0.5f,0.55f), new Color(0.9f,0.4f,0.4f) };
        for (int i = 0; i < names.Length; i++)
        {
            var go = GameObject.Find(names[i]);
            if (go == null) continue;
            go.transform.position = new Vector3((i - 1.5f) * 3f, 1f, 6f);
            if (go.GetComponent<MeshFilter>() == null)
            {
                var tmp = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                go.AddComponent<MeshFilter>().sharedMesh = tmp.GetComponent<MeshFilter>().sharedMesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = tmp.GetComponent<MeshRenderer>().sharedMaterial;
                go.AddComponent<CapsuleCollider>();
                Object.DestroyImmediate(tmp);
            }
            var r = go.GetComponent<Renderer>();
            if (r != null) r.material.color = colors[i];
            if (go.GetComponent<EnemyController>() == null) go.AddComponent<EnemyController>();
            Debug.Log("[SETUP] " + names[i] + " @ " + go.transform.position);
        }
    }
    [MenuItem("Tools/Fix Enemy Physics")]
    public static void FixPhysics()
    {
        string[] names = { "Enemy_Goblin", "Enemy_Slime", "Enemy_Wolf", "Enemy_Mushroom" };
        foreach (var n in names)
        {
            var go = GameObject.Find(n);
            if (go == null) continue;
            var rb = go.GetComponent<Rigidbody>();
            if (rb == null) rb = go.AddComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            rb.mass = 1f;
            if (go.GetComponent<CapsuleCollider>() == null) go.AddComponent<CapsuleCollider>();
            // ground snap
            RaycastHit hit;
            if (Physics.Raycast(go.transform.position + Vector3.up * 5f, Vector3.down, out hit, 20f))
                go.transform.position = new Vector3(go.transform.position.x, hit.point.y + 1f, go.transform.position.z);
            Debug.Log("[PHYS] " + n + " @ " + go.transform.position);
        }
    }
    [MenuItem("Tools/Place Enemies On Path")]
    public static void PlaceOnPath()
    {
        var player = GameObject.Find("Player");
        Vector3 basePos = player != null ? player.transform.position : Vector3.zero;
        Debug.Log("[PATH] player @ " + basePos);
        string[] names = { "Enemy_Goblin", "Enemy_Slime", "Enemy_Wolf", "Enemy_Mushroom" };
        for (int i = 0; i < names.Length; i++)
        {
            var go = GameObject.Find(names[i]);
            if (go == null) continue;
            Vector3 pos = basePos + new Vector3((i - 1.5f) * 2.5f, 0f, 5f);
            float y = pos.y;
            RaycastHit hit;
            if (Physics.Raycast(pos + Vector3.up * 30f, Vector3.down, out hit, 60f))
                y = hit.point.y;
            go.transform.position = new Vector3(pos.x, y + 1f, pos.z);
            Debug.Log("[PATH] " + names[i] + " @ " + go.transform.position);
        }
    }
    [MenuItem("Tools/Download Monsters")]
    public static void DownloadMonsters()
    {
        string url = "https://muse.ai/files/1428051107059750/2242958927100218/152a9utg2oyqamdadz2i11bx/monsters-for-unity.zip";
        if (string.IsNullOrEmpty(url)) { Debug.LogError("[DL] MONSTERS_URL yok"); return; }
        string zipPath = System.IO.Path.Combine(Application.temporaryCachePath, "monsters.zip");
        using (var client = new System.Net.WebClient())
            client.DownloadFile(url, zipPath);
        string dest = System.IO.Path.Combine(Application.dataPath, "Monsters");
        System.IO.Directory.CreateDirectory(dest);
        System.IO.Compression.ZipFile.ExtractToDirectory(zipPath, dest, true);
        AssetDatabase.Refresh();
        Debug.Log("[DL] Indirildi ve acildi: " + dest);
    }
    [MenuItem("Tools/Attach Monster Models")]
    public static void AttachModels()
    {
        var map = new System.Collections.Generic.Dictionary<string,string> {
            { "Enemy_Goblin", "Assets/Monsters/basics/LowPoly_Monsters_Basics/Models/FBX/Goblin.fbx" },
            { "Enemy_Slime", "Assets/Monsters/basics/LowPoly_Monsters_Basics/Models/FBX/Slime.fbx" },
            { "Enemy_Wolf", "Assets/Monsters/creatures/StylizedCreatures_FreeSampler/FBX/creature_dire_wolf.fbx" },
            { "Enemy_Mushroom", "Assets/Monsters/creatures/StylizedCreatures_FreeSampler/FBX/creature_mushroom_walker.fbx" },
        };
        foreach (var kv in map)
        {
            var go = GameObject.Find(kv.Key);
            if (go == null) { Debug.LogWarning("[ATTACH] yok: " + kv.Key); continue; }
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(kv.Value);
            if (prefab == null) { Debug.LogWarning("[ATTACH] model yok: " + kv.Value); continue; }
            var old = go.transform.Find("Model");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.name = "Model";
            inst.transform.SetParent(go.transform, false);
            inst.transform.localPosition = new Vector3(0f, -1f, 0f);
            var mf = go.GetComponent<MeshFilter>();
            if (mf != null) Object.DestroyImmediate(mf);
            var mr = go.GetComponent<MeshRenderer>();
            if (mr != null) Object.DestroyImmediate(mr);
            Debug.Log("[ATTACH] " + kv.Key + " model baglandi");
        }
    }
    [MenuItem("Tools/Setup Enemy Animators")]
    public static void SetupAnimators()
    {
        string[] names = { "Enemy_Goblin", "Enemy_Slime", "Enemy_Wolf", "Enemy_Mushroom" };
        foreach (var n in names)
        {
            var go = GameObject.Find(n);
            if (go == null) continue;
            var model = go.transform.Find("Model");
            if (model == null) continue;
            var anim = model.GetComponentInChildren<Animator>();
            if (anim == null) anim = model.gameObject.AddComponent<Animator>();
            // find clips in the model asset
            string[] guids = AssetDatabase.FindAssets("t:AnimationClip", new[] { "Assets/Monsters" });
            AnimationClip walk = null, idle = null;
            foreach (var g in guids)
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(p);
                if (clip == null) continue;
                string cn = clip.name.ToLower();
                string key = n.Replace("Enemy_","").ToLower();
                if (!p.ToLower().Contains(key) && !cn.Contains(key)) continue;
                if (cn.Contains("walk") || cn.Contains("run")) walk = clip;
                if (cn.Contains("idle")) idle = clip;
            }
            var ctrl = new UnityEditor.Animations.AnimatorController();
            string ctrlPath = "Assets/Monsters/" + n + ".controller";
            AssetDatabase.DeleteAsset(ctrlPath);
            ctrl = UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
            var sm = ctrl.layers[0].stateMachine;
            if (idle != null) { var s = sm.AddState("Idle"); s.motion = idle; sm.defaultState = s; }
            if (walk != null) { var s = sm.AddState("Walk"); s.motion = walk; }
            anim.runtimeAnimatorController = ctrl;
            Debug.Log("[ANIM] " + n + " idle=" + (idle != null ? idle.name : "yok") + " walk=" + (walk != null ? walk.name : "yok"));
        }
        AssetDatabase.SaveAssets();
    }
    [MenuItem("Tools/List Monster Clips")]
    public static void ListClips()
    {
        string[] paths = {
            "Assets/Monsters/basics/LowPoly_Monsters_Basics/Models/FBX/Goblin.fbx",
            "Assets/Monsters/basics/LowPoly_Monsters_Basics/Models/FBX/Slime.fbx",
            "Assets/Monsters/creatures/StylizedCreatures_FreeSampler/FBX/creature_dire_wolf.fbx",
            "Assets/Monsters/creatures/StylizedCreatures_FreeSampler/FBX/creature_mushroom_walker.fbx",
        };
        foreach (var p in paths)
        {
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(p))
                if (o is AnimationClip) Debug.Log("[CLIP] " + p.Split('/')[p.Split('/').Length-1] + " :: " + o.name);
        }
    }
    [MenuItem("Tools/Wire Enemy Animations")]
    public static void WireAnimations()
    {
        var map = new System.Collections.Generic.Dictionary<string,string> {
            { "Enemy_Goblin", "Assets/Monsters/basics/LowPoly_Monsters_Basics/Models/FBX/Goblin.fbx" },
            { "Enemy_Slime", "Assets/Monsters/basics/LowPoly_Monsters_Basics/Models/FBX/Slime.fbx" },
            { "Enemy_Wolf", "Assets/Monsters/creatures/StylizedCreatures_FreeSampler/FBX/creature_dire_wolf.fbx" },
            { "Enemy_Mushroom", "Assets/Monsters/creatures/StylizedCreatures_FreeSampler/FBX/creature_mushroom_walker.fbx" },
        };
        foreach (var kv in map)
        {
            var go = GameObject.Find(kv.Key);
            if (go == null) continue;
            var model = go.transform.Find("Model");
            if (model == null) continue;
            AnimationClip idle = null, walk = null, attack = null;
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(kv.Value))
            {
                var clip = o as AnimationClip;
                if (clip == null || clip.name.StartsWith("__preview__")) continue;
                string cn = clip.name.ToLower();
                if (cn.Contains("idle")) idle = clip;
                else if (cn.Contains("walk")) walk = clip;
                else if (cn.Contains("attack")) attack = clip;
            }
            string ctrlPath = "Assets/Monsters/" + kv.Key + ".controller";
            AssetDatabase.DeleteAsset(ctrlPath);
            var ctrl = UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
            ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
            ctrl.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
            var sm = ctrl.layers[0].stateMachine;
            UnityEditor.Animations.AnimatorState idleState = null, walkState = null;
            if (idle != null) { idleState = sm.AddState("Idle"); idleState.motion = idle; sm.defaultState = idleState; }
            if (walk != null) { walkState = sm.AddState("Walk"); walkState.motion = walk; }
            if (idleState != null && walkState != null)
            {
                var t1 = idleState.AddTransition(walkState);
                t1.AddCondition(UnityEditor.Animations.AnimatorConditionMode.Greater, 0.1f, "Speed");
                t1.hasExitTime = false; t1.duration = 0.15f;
                var t2 = walkState.AddTransition(idleState);
                t2.AddCondition(UnityEditor.Animations.AnimatorConditionMode.Less, 0.1f, "Speed");
                t2.hasExitTime = false; t2.duration = 0.15f;
            }
            if (attack != null)
            {
                var atk = sm.AddState("Attack"); atk.motion = attack;
                var ta = sm.AddAnyStateTransition(atk);
                ta.AddCondition(UnityEditor.Animations.AnimatorConditionMode.If, 0f, "Attack");
                ta.hasExitTime = false; ta.duration = 0.05f;
                if (idleState != null) { var tb = atk.AddTransition(idleState); tb.hasExitTime = true; tb.exitTime = 0.9f; tb.duration = 0.15f; }
            }
            var anim = model.GetComponentInChildren<Animator>();
            if (anim == null) anim = model.gameObject.AddComponent<Animator>();
            anim.runtimeAnimatorController = ctrl;
            anim.applyRootMotion = false;
            Debug.Log("[WIRE] " + kv.Key + " idle=" + (idle!=null) + " walk=" + (walk!=null) + " attack=" + (attack!=null));
        }
        AssetDatabase.SaveAssets();
    }
    [MenuItem("Tools/Ground Enemies")]
    public static void GroundEnemies()
    {
        string[] names = { "Enemy_Goblin", "Enemy_Slime", "Enemy_Wolf", "Enemy_Mushroom" };
        foreach (var n in names)
        {
            var go = GameObject.Find(n);
            if (go == null) continue;
            var model = go.transform.Find("Model");
            if (model == null) continue;
            // measure model bounds
            var rends = model.GetComponentsInChildren<Renderer>();
            Bounds b = new Bounds(model.position, Vector3.zero);
            bool first = true;
            foreach (var r in rends) { if (first) { b = r.bounds; first = false; } else b.Encapsulate(r.bounds); }
            float modelBottomOffset = b.min.y - go.transform.position.y;
            // terrain height under enemy
            RaycastHit hit;
            float groundY = go.transform.position.y;
            if (Physics.Raycast(go.transform.position + Vector3.up * 30f, Vector3.down, out hit, 60f))
                groundY = hit.point.y;
            float targetY = groundY - modelBottomOffset;
            go.transform.position = new Vector3(go.transform.position.x, targetY, go.transform.position.z);
            var rb = go.GetComponent<Rigidbody>();
            if (rb != null) { rb.useGravity = false; rb.isKinematic = true; }
            Debug.Log("[GROUND] " + n + " groundY=" + groundY.ToString("F2") + " bottomOffset=" + modelBottomOffset.ToString("F2") + " -> y=" + targetY.ToString("F2"));
        }
    }
    [MenuItem("Tools/Diagnose Enemies")]
    public static void Diagnose()
    {
        string[] names = { "Enemy_Goblin", "Enemy_Slime", "Enemy_Wolf", "Enemy_Mushroom" };
        foreach (var n in names)
        {
            var go = GameObject.Find(n);
            if (go == null) { Debug.Log("[DIAG] " + n + " yok"); continue; }
            var model = go.transform.Find("Model");
            var rends = model != null ? model.GetComponentsInChildren<Renderer>() : new Renderer[0];
            Bounds b = new Bounds(); bool first = true;
            foreach (var r in rends) { if (first) { b = r.bounds; first = false; } else b.Encapsulate(r.bounds); }
            RaycastHit hit; float groundY = -999f; string hitName = "-";
            if (Physics.Raycast(go.transform.position + Vector3.up * 30f, Vector3.down, out hit, 60f)) { groundY = hit.point.y; hitName = hit.collider.name; }
            var rb = go.GetComponent<Rigidbody>();
            var ec = go.GetComponent<EnemyController>();
            Debug.Log("[DIAG] " + n + " posY=" + go.transform.position.y.ToString("F2") + " boundsMinY=" + b.min.y.ToString("F2") + " boundsMaxY=" + b.max.y.ToString("F2") + " groundY=" + groundY.ToString("F2") + " hit=" + hitName + " rb=" + (rb != null ? ("kin=" + rb.isKinematic + " grav=" + rb.useGravity) : "yok") + " ec=" + (ec != null));
        }
        var player = GameObject.Find("Player");
        if (player != null) Debug.Log("[DIAG] Player @ " + player.transform.position);
    }
    [MenuItem("Tools/Ground Enemies v2")]
    public static void GroundV2()
    {
        string[] names = { "Enemy_Goblin", "Enemy_Slime", "Enemy_Wolf", "Enemy_Mushroom" };
        foreach (var n in names)
        {
            var go = GameObject.Find(n);
            if (go == null) continue;
            var hits = Physics.RaycastAll(go.transform.position + Vector3.up * 30f, Vector3.down, 60f);
            float bestY = float.MinValue; string hitName = "-";
            foreach (var h in hits) { if (h.collider.transform.IsChildOf(go.transform)) continue; if (h.point.y > bestY) { bestY = h.point.y; hitName = h.collider.name; } }
            if (bestY > float.MinValue)
                go.transform.position = new Vector3(go.transform.position.x, bestY + 1f, go.transform.position.z);
            Debug.Log("[GROUND2] " + n + " groundY=" + bestY.ToString("F2") + " hit=" + hitName + " -> y=" + go.transform.position.y.ToString("F2"));
        }
    }
    // Use this for initialization
    static void Start() {

    }

    // Update is called once per frame
    static void Update() {

    }

}
