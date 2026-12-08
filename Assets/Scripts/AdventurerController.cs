using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.IO;

public class AdventurerController : MonoBehaviour
{
    public float moveSpeed = 7f;
    public float animFrameTime = 0.11f;
    public float gravity = -22f;
    public float jumpSpeed = 8.5f;

    public float minX = 5f;
    public float maxX = 295f;
    public float minZ = 5f;
    public float maxZ = 295f;
    public float waterLevel = 15.5f;

    public Vector2 aimDir = new Vector2(0f, -1f);
    public bool useAimFacing = false;
    // Dis kuvvet (dodge/knockback): CombatController yazar, burada sonumlenir.
    public Vector3 impulseVel = Vector3.zero;
    public bool debugWalk = false;
    float groundedTimer = 0f;
    float logTimer = 0f;

    SpriteRenderer sr;
    CharacterController cc;
    Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
    List<Texture2D> keep = new List<Texture2D>();

    Vector2 moveInput;
    string yon = "Down";
    string anim = "idle";
    float timer = 0f;
    int frame = 0;
    bool dead = false;
    float jumpTimer = 0f;
    float dashTimer = 0f;
    float velY = 0f;

    static readonly string[] AnimNames = { "idle", "walk", "dash", "death", "jump" };

    float SampleRaw(Vector3 p)
    {
        float best = float.NegativeInfinity;
        foreach (var t in Terrain.activeTerrains)
        {
            Vector3 tp = t.transform.position;
            Vector3 size = t.terrainData.size;
            if (p.x >= tp.x && p.x <= tp.x + size.x && p.z >= tp.z && p.z <= tp.z + size.z)
                best = Mathf.Max(best, t.SampleHeight(p));
        }
        return best;
    }

    bool BlockedAt(Vector3 p)
    {
        float raw = SampleRaw(p);
        if (raw == float.NegativeInfinity) return true;
        return raw < waterLevel;
    }

    void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        cc = GetComponent<CharacterController>();
        var root = Application.dataPath + "/Sprites/AdventurerFemale";
        foreach (var path in Directory.GetFiles(root, "*.png", SearchOption.AllDirectories))
        {
            var parts = Path.GetFileNameWithoutExtension(path).Split('_');
            string a = parts[0].ToLowerInvariant();
            if (System.Array.IndexOf(AnimNames, a) < 0) continue;
            string y = parts.Length > 1 ? string.Join("_", parts, 1, parts.Length - 1) : "Down";
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, true);
            tex.LoadImage(File.ReadAllBytes(path));
            tex.Apply();
            tex.filterMode = FilterMode.Point;
            keep.Add(tex);
            int n = tex.width / 48;
            for (int i = 0; i < n; i++)
            {
                var spr = Sprite.Create(tex, new Rect(i * 48, 0, 48, 64), new Vector2(0.5f, 0.5f), 64f);
                sprites[a + "_" + y + "_" + i] = spr;
            }
        }
        Debug.Log("[Adventurer] sprite: " + sprites.Count);

        int sw = 64, sh = 32;
        var shadowTex = new Texture2D(sw, sh, TextureFormat.RGBA32, false);
        for (int yy = 0; yy < sh; yy++)
            for (int xx = 0; xx < sw; xx++)
            {
                float dx = (xx - sw / 2f) / (sw / 2f);
                float dy = (yy - sh / 2f) / (sh / 2f);
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(1f - d);
                shadowTex.SetPixel(xx, yy, new Color(0f, 0f, 0f, a * a * 0.55f));
            }
        shadowTex.Apply();
        keep.Add(shadowTex);
        Transform shadowGO = transform.Find("GroundShadow");
        if (shadowGO == null)
        {
            shadowGO = new GameObject("GroundShadow").transform;
            shadowGO.SetParent(transform);
            shadowGO.localPosition = new Vector3(0f, 0.05f, 0f);
            shadowGO.localRotation = Quaternion.Euler(65f, 0f, 0f);
            shadowGO.localScale = new Vector3(1.5f, 0.9f, 1f);
        }
        var ss = shadowGO.GetComponent<SpriteRenderer>();
        if (ss == null) ss = shadowGO.gameObject.AddComponent<SpriteRenderer>();
        ss.sprite = Sprite.Create(shadowTex, new Rect(0, 0, sw, sh), new Vector2(0.5f, 0.5f), 64f);
        ss.color = Color.white;
        ss.sortingOrder = -1;
    }



    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || cc == null) return;
        float dt = Time.deltaTime;
        float x = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
        float y = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
        if (debugWalk) { x = 0.3f; y = 1f; }
        moveInput = new Vector2(x, y);

        if (kb.xKey.wasPressedThisFrame) dead = true;
        if (cc.isGrounded) groundedTimer = 0.15f; else groundedTimer -= dt;
        bool grounded = groundedTimer > 0f;
        if (!dead)
        {
            if (kb.spaceKey.wasPressedThisFrame && grounded) { velY = jumpSpeed; jumpTimer = 0.7f; groundedTimer = 0f; }
            if (kb.leftShiftKey.wasPressedThisFrame) dashTimer = 0.35f;
        }
        jumpTimer = Mathf.Max(0f, jumpTimer - dt);
        dashTimer = Mathf.Max(0f, dashTimer - dt);

        if (dead) anim = "death";
        else if (!grounded && (velY > 1f || jumpTimer > 0f)) anim = "jump";
        else if (dashTimer > 0f) anim = "dash";
        else if (moveInput.sqrMagnitude > 0.01f) anim = "walk";
        else anim = "idle";

        if (useAimFacing && aimDir.sqrMagnitude > 0.01f) yon = YonBul(aimDir);
        else if (moveInput.sqrMagnitude > 0.01f) yon = YonBul(moveInput);

        var combat = GetComponent<CombatController>();
        float speed = moveSpeed * (dashTimer > 0f ? 2.2f : 1f);
        Vector3 horiz = new Vector3(moveInput.x, 0f, moveInput.y) * speed;
        if (combat != null && combat.movementLocked) horiz = Vector3.zero;

        Vector3 cand = transform.position + horiz * dt;
        cand.x = Mathf.Clamp(cand.x, minX, maxX);
        cand.z = Mathf.Clamp(cand.z, minZ, maxZ);
        if (BlockedAt(cand))
        {
            Vector3 cx = new Vector3(cand.x, transform.position.y, transform.position.z);
            Vector3 cz = new Vector3(transform.position.x, transform.position.y, cand.z);
            if (!BlockedAt(cx)) horiz = new Vector3(horiz.x, 0f, 0f);
            else if (!BlockedAt(cz)) horiz = new Vector3(0f, 0f, horiz.z);
            else horiz = Vector3.zero;
        }

        if (cc.isGrounded && velY < 0f) velY = -4f;
        velY += gravity * dt;

        Vector3 vel = horiz + impulseVel + Vector3.up * velY;
        cc.Move(vel * dt);
        impulseVel *= Mathf.Max(0f, 1f - 8f * dt);

        timer += dt;
        frame = (int)(timer / animFrameTime);
        if (dead) frame = Mathf.Min(frame, 7);
        else frame %= 8;

        string key = anim + "_" + yon + "_" + frame;
        if (sr != null && sprites.ContainsKey(key)) sr.sprite = sprites[key];

        if (debugWalk)
        {
            logTimer -= dt;
            if (logTimer <= 0f)
            {
                logTimer = 0.4f;
                Debug.Log("[Walk] pos=" + transform.position.ToString("F1") + " anim=" + key + " grounded=" + cc.isGrounded + " velY=" + velY.ToString("F1"));
            }
        }
    }


    string YonBul(Vector2 v)
    {
        float x = v.x, y = v.y;
        if (y < -0.33f) return x > 0.33f ? "Right_Down" : (x < -0.33f ? "Left_Down" : "Down");
        if (y > 0.33f) return x > 0.33f ? "Right_Up" : (x < -0.33f ? "Left_Up" : "Up");
        return x > 0f ? "Right_Up" : "Left_Up";
    }


    void LateUpdate()
    {
        var cam = Camera.main;
        if (cam == null) return;
        var pivot = transform.Find("SpritePivot");
        if (pivot == null) return;
        pivot.rotation = Quaternion.Euler(cam.transform.eulerAngles.x, 0f, 0f);
        pivot.position = transform.position;
    }


}





