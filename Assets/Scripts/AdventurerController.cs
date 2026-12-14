using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.IO;

public class AdventurerController : MonoBehaviour
{
    [Header("Hareket")]
    public float moveSpeed = 7f;
    public float animFrameTime = 0.11f;
    public float gravity = -22f;
    public float jumpSpeed = 8.5f;

    [Header("3B terrain sinirlari (Demo sahnesi)")]
    public float minX = 5f;
    public float maxX = 295f;
    public float minZ = 5f;
    public float maxZ = 295f;
    public float waterLevel = 15.5f;

    [Header("2.5B cadde sinirlari (CyberScene)")]
    public float minX2D = -4.5f;
    public float maxX2D = 4.5f;
    public float minZ2D = -30f;
    public float maxZ2D = 60f;
    public float groundY = 0.9f;
    public float plazaMinZ = 22f;
    public float plazaMaxZ = 50f;
    public float plazaHalfX = 8.5f;

    public Vector2 aimDir = new Vector2(0f, -1f);
    public bool useAimFacing = false;
    // Dis kuvvet (dodge/knockback): CombatController yazar, burada sonumlenir.
    public Vector3 impulseVel = Vector3.zero;
    public bool debugWalk = false;
    public Vector2 testMove = Vector2.zero; // temp test (kollisions)

    [Header("2.5B ziplama / carpan")]
    public float colHalfXZ = 0.7f; // carpan yarari (sprite bounds okunamazsa fallback)

    SpriteRenderer sr;
    CharacterController cc;
    Rigidbody rb;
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
    float groundedTimer = 0f;
    float logTimer = 0f;

    static readonly string[] AnimNames = { "idle", "walk", "dash", "death", "jump" };

    // 3B mod: CharacterController var ve terrain var. Aksi halde 2.5B cadde modu.
    bool Is3D => cc != null && Terrain.activeTerrains != null && Terrain.activeTerrains.Length > 0;

    void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        cc = GetComponent<CharacterController>();
        rb = GetComponent<Rigidbody>();
        if (rb != null) { rb.isKinematic = true; rb.constraints = RigidbodyConstraints.None; } // CC ile çakışmasin (Unity 6'da simulated kaldırıldı)

        // Demo'da aktif kamera etiketi MainCamera değil; tag'dan bağımsız bul.
        Camera cam = null;
        foreach (var c in Camera.allCameras)
        {
            if (c.gameObject.activeInHierarchy && c.GetComponent<CameraFollow>() != null)
            {
                cam = c;
                break;
            }
        }
        if (cam == null) cam = Camera.main;
        if (cam != null)
        {
            var cf = cam.GetComponent<CameraFollow>();
            if (cf != null)
            {
                cf.enabled = true;
                if (cf.target == null) cf.target = transform;
            }
        }

        if (!Is3D && rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        LoadSprites();
        SetupShadow();

        // Demo'daki SpriteRenderer URP/Lit malzemesinde kalabiliyor; sprite için
        // varsayılan (unlit) sprite malzemesine çekmiyoruz -> siyah kutu görünümünü önler.
        if (sr != null)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            if (sh != null) sr.material = new Material(sh);
        }
        if (sr != null && sprites.Count > 0)
        {
            Sprite any = null;
            foreach (var kv in sprites) { if (kv.Value != null) { any = kv.Value; break; } }
            if (any != null) sr.sprite = any;
            Debug.Log("[SPR] count=" + sprites.Count
                + " hasIdleDown0=" + sprites.ContainsKey("idle_Down_0")
                + " hasWalkUp2=" + sprites.ContainsKey("walk_Up_2")
                + " any=" + (any != null ? any.name : "NULL"));
        }
        Debug.Log($"[DIAG] start sr={(sr!=null)} mat={(sr!=null&&sr.material!=null?sr.material.shader.name:"NULL")} sprite={(sr!=null&&sr.sprite!=null?sr.sprite.name:"NULL")} count={sprites.Count}");
    }

    void LoadSprites()
    {
        var root = Application.dataPath + "/Sprites/AdventurerFemale";
        if (!Directory.Exists(root))
        {
            Debug.LogError("[Adventurer] sprite klasoru yok: " + root);
            return;
        }

        foreach (var path in Directory.GetFiles(root, "*.png", SearchOption.AllDirectories))
        {
            var parts = Path.GetFileNameWithoutExtension(path).Split('_');
            var a = parts[0].ToLowerInvariant();
            if (System.Array.IndexOf(AnimNames, a) < 0) continue;

            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, true);
            tex.LoadImage(File.ReadAllBytes(path));
            			tex.Apply();
            			// Koyu sprite artini ac (ortalama ~60/255 -> ~120/255)
            			{
            				var px = tex.GetPixels();
            				for (int i = 0; i < px.Length; i++) { var c = px[i]; px[i] = new Color(Mathf.Min(1f, c.r * 2f), Mathf.Min(1f, c.g * 2f), Mathf.Min(1f, c.b * 2f), c.a); }
            				tex.SetPixels(px); tex.Apply();
            			}
            			tex.filterMode = FilterMode.Point;
            keep.Add(tex);

            // Sadece 384x64 sayfalar karelere bolunur (8 kare x 48x64).
            // 384x384 atlaslar atlasi: yanlis piksellerle dogru kareleri eziyordu.
            if (tex.width != 384 || tex.height != 64) continue;

            int n = tex.width / 48;
            for (int i = 0; i < n; i++)
            {
                var spr = Sprite.Create(tex, new Rect(i * 48, 0, 48, 64), new Vector2(0.5f, 0.5f), 64f);
                sprites[a + "_" + NormalizeDir(parts, 1) + "_" + i] = spr;
            }
        }
        Debug.Log("[Adventurer] sprite sayisi: " + sprites.Count);
    }

    // "Jump_up.png" -> "Up", "Idle_Left_Down.png" -> "Left_Down"
    static string NormalizeDir(string[] parts, int start)
    {
        if (parts.Length <= start) return "Down";
        var sb = new System.Text.StringBuilder();
        for (int i = start; i < parts.Length; i++)
        {
            if (i > start) sb.Append('_');
            string p = parts[i];
            if (p.Length == 0) continue;
            sb.Append(char.ToUpperInvariant(p[0]));
            sb.Append(p.Substring(1).ToLowerInvariant());
        }
        return sb.Length == 0 ? "Down" : sb.ToString();
    }

    void SetupShadow()
    {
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
            shadowGO.SetParent(transform, false);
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
        if (kb == null) return;

        float dt = Time.deltaTime;
        float x = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
        float y = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
        if (debugWalk) { x = 0.3f; y = 1f; }
        if (testMove != Vector2.zero) { x = testMove.x; y = testMove.y; }
        moveInput = new Vector2(x, y);

        if (kb.xKey.wasPressedThisFrame) dead = true;

        if (Is3D)
        {
            if (cc.isGrounded) groundedTimer = 0.15f; else groundedTimer -= dt;
            bool grounded = groundedTimer > 0f;
            if (!dead)
            {
                if (kb.spaceKey.wasPressedThisFrame && grounded) { velY = jumpSpeed; jumpTimer = 0.7f; groundedTimer = 0f; }
                if (kb.leftShiftKey.wasPressedThisFrame) dashTimer = 0.35f;
            }
            jumpTimer = Mathf.Max(0f, jumpTimer - dt);
            dashTimer = Mathf.Max(0f, dashTimer - dt);
        }
        else
        {
            dashTimer = Mathf.Max(0f, dashTimer - dt);
            if (!dead && transform.position.y <= groundY + 0.05f && kb.spaceKey.wasPressedThisFrame)
            {
                velY = jumpSpeed;
                jumpTimer = 0.7f;
                groundedTimer = 0f;
            }
        }

        bool airborne2D = !Is3D && transform.position.y > groundY + 0.05f;
        if (dead) anim = "death";
        else if ((Is3D && !cc.isGrounded && (velY > 1f || jumpTimer > 0f)) || airborne2D) anim = "jump";
        else if (dashTimer > 0f) anim = "dash";
        else if (moveInput.sqrMagnitude > 0.01f) anim = "walk";
        else anim = "idle";

        if (useAimFacing && aimDir.sqrMagnitude > 0.01f) yon = YonBul(aimDir);
        else if (moveInput.sqrMagnitude > 0.01f) yon = YonBul(moveInput);

        var combat = GetComponent<CombatController>();
        float speed = moveSpeed * (dashTimer > 0f ? 2.2f : 1f);
        Vector3 horiz = new Vector3(moveInput.x, 0f, moveInput.y) * speed;
        if (combat != null && combat.movementLocked) horiz = Vector3.zero;

        if (Is3D) Move3D(horiz, dt);
        else Move2D(horiz, dt);

        timer += dt;
        frame = (int)(timer / animFrameTime);
        if (dead) frame = Mathf.Min(frame, 7);
        else frame %= 8;

        string key = anim + "_" + yon + "_" + frame;
        if (sr != null && sprites.ContainsKey(key) && sprites[key] != null) sr.sprite = sprites[key];

        if (debugWalk)
        {
            logTimer -= dt;
            if (logTimer <= 0f)
            {
                logTimer = 0.4f;
                Debug.Log("[Walk] pos=" + transform.position.ToString("F1") + " anim=" + key +
                          " mode=" + (Is3D ? "3D" : "2D") + " velY=" + velY.ToString("F1"));
            }
        }
    }

    void Move3D(Vector3 horiz, float dt)
    {
        if (cc == null) return;

        if (cc.isGrounded && velY < 0f) velY = -4f;
        velY += gravity * dt;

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

        Vector3 vel = horiz + impulseVel + Vector3.up * velY;
        cc.Move(vel * dt);
        impulseVel *= Mathf.Max(0f, 1f - 8f * dt);

        float gy = GroundYAt(transform.position);
        if (gy > 0f && transform.position.y < gy + 0.1f)
            transform.position = new Vector3(transform.position.x, gy + 0.1f, transform.position.z);
    }

    void Move2D(Vector3 horiz, float dt)
    {
        Vector3 p = transform.position;
        bool airborne = p.y > groundY + 0.01f || velY > 0f;

        // Yatay hedef: hareket + koridor sinirlari + knockback
        Vector3 np = p;
        np.x += horiz.x * dt;
        np.z += horiz.z * dt;
        bool inPlaza = np.z >= plazaMinZ && np.z <= plazaMaxZ;
        float limX = inPlaza ? plazaHalfX : 4.5f;
        np.x = Mathf.Clamp(np.x, -limX, limX);
        np.z = Mathf.Clamp(np.z, minZ2D, maxZ2D);
        np.x += impulseVel.x * dt;
        np.z += impulseVel.z * dt;
        impulseVel = new Vector3(impulseVel.x, 0f, impulseVel.z) * Mathf.Max(0f, 1f - 8f * dt);

        // Carpisma: duvar/bina/objeye gecme (x ve z ayri engellenir -> duvar dogrusunda yanlara kayar)
        np = BlockWalls(p, np);

        // Dikey: ziplama + gravity; groundY'ye dusunce yerinde kal
        float y = groundY;
        if (airborne)
        {
            velY += gravity * dt;
            y = p.y + velY * dt;
            if (y <= groundY) { y = groundY; velY = 0f; }
        }
        else velY = 0f;

        transform.position = new Vector3(np.x, y, np.z);
    }

    Vector3 BlockWalls(Vector3 cur, Vector3 target)
    {
        float hx = CollisionHalf();
        float stepX = target.x - cur.x;
        float stepZ = target.z - cur.z;
        if (Mathf.Abs(stepX) > 0.0001f && WallAt(cur.x + stepX, cur.z, hx)) stepX = 0f;
        if (Mathf.Abs(stepZ) > 0.0001f && WallAt(cur.x, cur.z + stepZ, hx)) stepZ = 0f;
        return new Vector3(cur.x + stepX, cur.y, cur.z + stepZ);
    }

    bool WallAt(float x, float z, float hx)
    {
        // Ayak seviyesinin üstünde, yere denk gelmeyecek boyda kutu: duvarlar (y~0-12) tutar,
        // yer collider'i (y=0) takilmaz. Kafa yukari, ayak altinda kalmasin diye x-yardan bak.
        Vector3 center = new Vector3(x, groundY + 1.0f, z);
        Vector3 half = new Vector3(hx, 1.0f, hx);
        return Physics.CheckBox(center, half, Quaternion.identity, ~0);
    }

    float CollisionHalf()
    {
        // Karpar boyu sprite'in görünen genişliğine göre (scale 6 vs 1 farkını otomatik yakalar)
        if (sr != null)
        {
            var b = sr.bounds;
            if (b.size.x > 0.01f) return Mathf.Clamp(b.size.x * 0.5f, 0.4f, 3f);
        }
        return colHalfXZ;
    }

    float GroundYAt(Vector3 p)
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
        if (Terrain.activeTerrains == null || Terrain.activeTerrains.Length == 0) return false;
        float raw = GroundYAt(p);
        if (raw <= 0f) return false;
        return raw < waterLevel;
    }

    string YonBul(Vector2 v)
    {
        float x = v.x, y = v.y;
        if (y < -0.33f) return x > 0.33f ? "Right_Down" : (x < -0.33f ? "Left_Down" : "Down");
        if (y > 0.33f) return x > 0.33f ? "Right_Up" : (x < -0.33f ? "Left_Up" : "Up");
        return x > 0.33f ? "Right_Down" : (x < -0.33f ? "Left_Down" : "Down");
    }

    // SpritePivot varsa billboard yap; yoksa (CyberScene) sprite kameraya dogru durur.
    void LateUpdate()
    {
        var pivot = transform.Find("SpritePivot");
        if (pivot == null) return;
        var cam = Camera.main;
        if (cam == null) return;
        pivot.rotation = Quaternion.Euler(cam.transform.eulerAngles.x, 0f, 0f);
        pivot.position = transform.position;
    }
}
