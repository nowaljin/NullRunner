using UnityEngine;
using System.Collections;

public class CitySetup
{

    // Use this for initialization
    [UnityEditor.MenuItem("Tools/NullRunner/City Setup")]
    [UnityEditor.MenuItem("Tools/NullRunner/City Setup")]
    [UnityEditor.MenuItem("Tools/NullRunner/City Setup")]
    [UnityEditor.MenuItem("Tools/NullRunner/City Setup")]
    [UnityEditor.MenuItem("Tools/NullRunner/City Setup")]
    [UnityEditor.MenuItem("Tools/NullRunner/City Setup")]
    [UnityEditor.MenuItem("Tools/NullRunner/City Setup")]
    public static void Run()
    {
        var enemy = UnityEngine.GameObject.Find("Enemy");
        if (enemy == null) enemy = new UnityEngine.GameObject("Enemy");
        enemy.transform.position = new UnityEngine.Vector3(0f, 1f, 3.2f);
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
            mat.color = new UnityEngine.Color(0.55f, 0.2f, 0.6f);
            mr.sharedMaterial = mat;
        }
        mr.sharedMaterial.EnableKeyword("_EMISSION");
        mr.sharedMaterial.SetColor("_EmissionColor", new UnityEngine.Color(0.35f, 0.08f, 0.4f));
        if (enemy.GetComponent<UnityEngine.CapsuleCollider>() == null) enemy.AddComponent<UnityEngine.CapsuleCollider>();
        if (enemy.GetComponent<EnemyController>() == null) enemy.AddComponent<EnemyController>();

        var player = UnityEngine.GameObject.Find("Player");
        if (player != null)
        {
            player.transform.position = new UnityEngine.Vector3(0f, 0.9f, 1f);
            var ac = player.GetComponent<AdventurerController>();
            if (ac != null)
            {
                ac.minX = -9f; ac.maxX = 9f; ac.minZ = -30f; ac.maxZ = 90f;
                ac.groundY = 0.9f; ac.usePlaza = false;
            }
            var cc = player.GetComponent<CombatController>();
            if (cc != null)
            {
                cc.debugLight = false; cc.debugHeavy = false;
                cc.debugDodge = false; cc.debugDamage = false;
                cc.forceUnlock = false;
            }
            var lightT = player.transform.Find("PlayerLight");
            UnityEngine.Light li;
            if (lightT == null)
            {
                var lo = new UnityEngine.GameObject("PlayerLight");
                lo.transform.SetParent(player.transform);
                lo.transform.localPosition = new UnityEngine.Vector3(0f, 2f, 0f);
                li = lo.AddComponent<UnityEngine.Light>();
            }
            else li = lightT.GetComponent<UnityEngine.Light>();
            li.type = UnityEngine.LightType.Point;
            li.range = 26f; li.intensity = 6f;
            li.color = new UnityEngine.Color(1f, 0.9f, 0.75f);
        }

        // Harita aydinlatma: ambient + yonlu isik + kamera post-processing exposure.
        UnityEngine.RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        UnityEngine.RenderSettings.ambientLight = new UnityEngine.Color(0.75f, 0.78f, 0.86f);
        UnityEngine.RenderSettings.ambientIntensity = 1.7f;
        if (UnityEngine.RenderSettings.skybox != null && UnityEngine.RenderSettings.skybox.HasProperty("_Exposure"))
            UnityEngine.RenderSettings.skybox.SetFloat("_Exposure", 1.8f);
        UnityEngine.RenderSettings.fogColor = new UnityEngine.Color(0.36f, 0.38f, 0.46f);
        if (UnityEngine.RenderSettings.fogDensity > 0.004f) UnityEngine.RenderSettings.fogDensity = 0.004f;
        foreach (var l in UnityEngine.Object.FindObjectsByType<UnityEngine.Light>(UnityEngine.FindObjectsSortMode.None))
        {
            if (l.type == UnityEngine.LightType.Directional)
            {
                l.enabled = true;
                l.intensity = 2.6f;
                l.color = new UnityEngine.Color(0.88f, 0.9f, 1f);
            }
        }
        var cam = UnityEngine.Camera.main;
        if (cam != null)
        {
            var uac = cam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            if (uac != null) uac.renderPostProcessing = true;
        }
        UnityEngine.Rendering.Volume vol = null;
        foreach (var v in UnityEngine.Object.FindObjectsByType<UnityEngine.Rendering.Volume>(UnityEngine.FindObjectsSortMode.None))
            if (v.isGlobal) { vol = v; break; }
        if (vol == null)
        {
            var vo = new UnityEngine.GameObject("Global Volume");
            vol = vo.AddComponent<UnityEngine.Rendering.Volume>();
            vol.isGlobal = true;
            vol.priority = 10f;
            var prof = UnityEngine.ScriptableObject.CreateInstance<UnityEngine.Rendering.VolumeProfile>();
            UnityEditor.AssetDatabase.CreateAsset(prof, "Assets/CityVolumeProfile.asset");
            vol.sharedProfile = prof;
        }
        var profile = vol.sharedProfile != null ? vol.sharedProfile : vol.profile;
        if (profile != null)
        {
            if (!profile.TryGet<UnityEngine.Rendering.Universal.ColorAdjustments>(out var ca))
                ca = profile.Add<UnityEngine.Rendering.Universal.ColorAdjustments>();
            ca.postExposure.overrideState = true;
            ca.postExposure.value = 1.5f;
            ca.contrast.overrideState = true;
            ca.contrast.value = 8f;
            UnityEditor.EditorUtility.SetDirty(profile);
        }
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        UnityEngine.Debug.Log("[CitySetup] done");
    }








    // Update is called once per frame
    void Update() {

    }



    [UnityEditor.MenuItem("Tools/NullRunner/Copy Screenshot")]
    public static void CopyShot()
    {
        string src = System.IO.Path.Combine(UnityEngine.Application.dataPath, "..", "Logs", "screen.png");
        string dir = System.IO.Path.Combine(UnityEngine.Application.dataPath, "Captures");
        System.IO.Directory.CreateDirectory(dir);
        string dst = System.IO.Path.Combine(dir, "screen.png");
        System.IO.File.Copy(src, dst, true);
        UnityEditor.AssetDatabase.ImportAsset("Assets/Captures/screen.png");
        UnityEngine.Debug.Log("[CitySetup] screenshot copied");
    }
}
