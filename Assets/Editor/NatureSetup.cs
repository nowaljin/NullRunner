using UnityEngine;
using System.Collections;

public class NatureSetup
{

    // Use this for initialization
    [UnityEditor.MenuItem("Tools/NullRunner/Nature Setup")]
    [UnityEditor.MenuItem("Tools/NullRunner/Nature Setup")]
    public static void Run()
    {
        // Kamera Controller'in cocugu olabilir: once kok'e al, sonra demo kontrolcusunu kapat.
        var cam = UnityEngine.Camera.main;
        if (cam == null)
        {
            foreach (var c in UnityEngine.Object.FindObjectsByType<UnityEngine.Camera>(UnityEngine.FindObjectsInactive.Include))
                if (c.CompareTag("MainCamera")) { cam = c; break; }
        }
        if (cam != null)
        {
            cam.transform.SetParent(null);
            cam.gameObject.SetActive(true);
            foreach (var mb in cam.GetComponents<UnityEngine.MonoBehaviour>())
                if (mb.GetType().Name == "CameraMovement") mb.enabled = false;
            var cf = cam.GetComponent<CameraFollow>();
            if (cf == null) cf = cam.gameObject.AddComponent<CameraFollow>();
            cf.pitch = 40f; cf.yaw = 0f; cf.distance = 18f; cf.orthSize = 6f; cf.smooth = 6f;
            if (cam.GetComponent<CombatHUD>() == null) cam.gameObject.AddComponent<CombatHUD>();
            if (cam.GetComponent<ScreenShot>() == null) cam.gameObject.AddComponent<ScreenShot>();
        }
        var ctrl = UnityEngine.GameObject.Find("Controller");
        if (ctrl != null) ctrl.SetActive(false);

        var terrain = UnityEngine.GameObject.Find("LandTerrain")?.GetComponent<UnityEngine.Terrain>();
        UnityEngine.Vector3 spawn = new UnityEngine.Vector3(170f, 5f, 166f);
        if (terrain != null) spawn.y = terrain.SampleHeight(spawn) + 0.9f;

        var player = UnityEngine.GameObject.Find("Player");
        if (player == null) player = new UnityEngine.GameObject("Player");
        player.transform.position = spawn;
        player.transform.localScale = new UnityEngine.Vector3(6f, 6f, 6f);
        var sr = player.GetComponent<UnityEngine.SpriteRenderer>();
        if (sr == null) sr = player.AddComponent<UnityEngine.SpriteRenderer>();
        var idle = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Sprite>("Assets/NullRunnerMaterials/PlayerIdleDown.asset");
        if (idle != null) sr.sprite = idle;
        sr.sortingOrder = 0;
        var rb = player.GetComponent<UnityEngine.Rigidbody>();
        if (rb == null) rb = player.AddComponent<UnityEngine.Rigidbody>();
        rb.useGravity = false;
        rb.constraints = UnityEngine.RigidbodyConstraints.FreezePositionY | UnityEngine.RigidbodyConstraints.FreezeRotation;
        var ac = player.GetComponent<AdventurerController>();
        if (ac == null) ac = player.AddComponent<AdventurerController>();
        ac.moveSpeed = 7f; ac.minX = 5f; ac.maxX = 295f; ac.minZ = 5f; ac.maxZ = 295f;
        ac.groundY = 0.9f; ac.usePlaza = false; ac.useTerrainHeight = true;
        var cc = player.GetComponent<CombatController>();
        if (cc == null) cc = player.AddComponent<CombatController>();
        cc.debugLight = false; cc.debugHeavy = false; cc.debugDodge = false; cc.debugDamage = false; cc.forceUnlock = false;

        var shadowT = player.transform.Find("GroundShadow");
        if (shadowT == null)
        {
            var so = new UnityEngine.GameObject("GroundShadow");
            so.transform.SetParent(player.transform);
            shadowT = so.transform;
        }
        shadowT.localPosition = new UnityEngine.Vector3(0f, -0.8f, 0f);
        var ssr = shadowT.GetComponent<UnityEngine.SpriteRenderer>();
        if (ssr == null) ssr = shadowT.gameObject.AddComponent<UnityEngine.SpriteRenderer>();
        var shSpr = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Sprite>("Assets/NullRunnerMaterials/ShadowSprite.asset");
        if (shSpr != null) ssr.sprite = shSpr;
        ssr.sortingOrder = -1;

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        UnityEngine.Debug.Log("[NatureSetup] done spawn=" + spawn + " cam=" + (cam != null ? cam.name : "yok"));
    }



    // Update is called once per frame
    void Update() {

    }



    [UnityEditor.MenuItem("Tools/NullRunner/Fix Camera")]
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
        cf.pitch = 40f; cf.yaw = 0f; cf.distance = 18f; cf.orthSize = 6f; cf.smooth = 6f;
        if (cam.GetComponent<CombatHUD>() == null) cam.gameObject.AddComponent<CombatHUD>();
        if (cam.GetComponent<ScreenShot>() == null) cam.gameObject.AddComponent<ScreenShot>();
        var player = UnityEngine.GameObject.Find("Player");
        if (player != null)
        {
            UnityEngine.Vector3 p = player.transform.position;
            cam.transform.position = new UnityEngine.Vector3(p.x, p.y + 11.6f, p.z - 13.8f);
            cam.transform.rotation = UnityEngine.Quaternion.Euler(40f, 0f, 0f);
        }
        var ctrl = UnityEngine.GameObject.Find("Controller");
        if (ctrl != null) ctrl.SetActive(false);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        UnityEngine.Debug.Log("[FixCamera] done cam=" + cam.name + " active=" + cam.gameObject.activeInHierarchy + " pos=" + cam.transform.position);
    }

}
