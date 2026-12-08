using UnityEngine;
using System.Collections;

public class Shooter : MonoBehaviour
{
    public float fireInterval = 0.16f;
    public float bulletSpeed = 42f;
    public float bulletLife = 1.4f;
    public float bulletDamage = 25f;
    public float spreadDeg = 1.6f;
    public bool debugFire = false;
    public bool debugAimEnemy = false;

    AdventurerController ac;
    Transform gunPivot;
    Transform muzzle;
    GameObject flashQuad;
    Light flashLight;
    float fireTimer = 0f;
    float flashTimer = 0f;
    float lastFireTime = -10f;
    Vector2 aimDir = new Vector2(0f, 1f);
    int shotCount = 0;

    class Bullet
    {
        public GameObject go;
        public Vector3 dir;
        public float life;
        public bool active;
    }
    Bullet[] bullets = new Bullet[28];
    GameObject[] sparks = new GameObject[10];
    float[] sparkLife = new float[10];

    Texture2D MakeGlowTex()
    {
        int s = 64;
        var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
        for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(s / 2, s / 2)) / (s / 2);
                float a = Mathf.Clamp01(1f - d);
                tex.SetPixel(x, y, new Color(1f, 0.75f, 0.35f, a * a));
            }
        tex.Apply();
        return tex;
    }

    Material Mat(Color c, float emission = 0f)
    {
        var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.color = c;
        if (emission > 0f)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", c * emission);
        }
        return m;
    }

    GameObject Part(string name, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat, Transform parent)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        Destroy(go.GetComponent<Collider>());
        return go;
    }

    void Start()
    {
        ac = GetComponent<AdventurerController>();
        gunPivot = new GameObject("GunPivot").transform;
        gunPivot.SetParent(transform);
        gunPivot.localPosition = new Vector3(0f, 1.15f, 0f);
        gunPivot.localScale = Vector3.one;

        var dark = Mat(new Color(0.13f, 0.13f, 0.16f));
        var accent = Mat(new Color(0.75f, 0.45f, 0.15f));
        var gun = new GameObject("Gun").transform;
        gun.SetParent(gunPivot);
        gun.localPosition = new Vector3(0.18f, 0f, 0.26f);
        Part("Body", PrimitiveType.Cube, new Vector3(0f, 0f, 0f), new Vector3(0.16f, 0.2f, 0.85f), dark, gun);
        Part("Barrel", PrimitiveType.Cylinder, new Vector3(0f, 0.03f, 0.6f), new Vector3(0.09f, 0.35f, 0.09f), dark, gun)
            .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Part("Grip", PrimitiveType.Cube, new Vector3(0f, -0.22f, -0.25f), new Vector3(0.13f, 0.32f, 0.16f), accent, gun)
            .transform.localRotation = Quaternion.Euler(18f, 0f, 0f);
        Part("Mag", PrimitiveType.Cube, new Vector3(0f, -0.26f, 0.15f), new Vector3(0.12f, 0.34f, 0.18f), dark, gun)
            .transform.localRotation = Quaternion.Euler(-10f, 0f, 0f);
        Part("Sight", PrimitiveType.Cube, new Vector3(0f, 0.16f, 0.1f), new Vector3(0.05f, 0.08f, 0.2f), accent, gun);

        muzzle = new GameObject("Muzzle").transform;
        muzzle.SetParent(gun);
        muzzle.localPosition = new Vector3(0f, 0.03f, 0.95f);

        var glowTex = MakeGlowTex();
        flashQuad = new GameObject("MuzzleFlash");
        flashQuad.transform.SetParent(muzzle);
        flashQuad.transform.localPosition = Vector3.zero;
        var fmr = flashQuad.AddComponent<MeshRenderer>();
        flashQuad.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
        var fmat = new Material(Shader.Find("Sprites/Default"));
        fmat.mainTexture = glowTex;
        fmr.sharedMaterial = fmat;
        flashQuad.transform.localScale = new Vector3(1.4f, 1.4f, 1f);
        flashQuad.SetActive(false);

        var lo = new GameObject("FlashLight");
        lo.transform.SetParent(muzzle);
        flashLight = lo.AddComponent<Light>();
        flashLight.type = LightType.Point;
        flashLight.range = 9f;
        flashLight.color = new Color(1f, 0.7f, 0.35f);
        flashLight.intensity = 0f;

        var bulletMat = Mat(new Color(1f, 0.62f, 0.2f), 3f);
        for (int i = 0; i < bullets.Length; i++)
        {
            var go = new GameObject("Bullet" + i);
            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
            go.AddComponent<MeshRenderer>().sharedMaterial = bulletMat;
            go.transform.localScale = new Vector3(0.14f, 0.14f, 0.7f);
            var tr = go.AddComponent<TrailRenderer>();
            tr.time = 0.09f;
            tr.startWidth = 0.12f;
            tr.endWidth = 0f;
            tr.material = bulletMat;
            go.SetActive(false);
            bullets[i] = new Bullet { go = go, active = false };
        }
        for (int i = 0; i < sparks.Length; i++)
        {
            var go = new GameObject("Spark" + i);
            go.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
            go.AddComponent<MeshRenderer>().sharedMaterial = fmat;
            go.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
            go.SetActive(false);
            sparks[i] = go;
        }
        Debug.Log("[Shooter] hazir");
    }



    Vector3 AimPoint()
    {
        var cam = Camera.main;
        if (cam == null) return transform.position + Vector3.forward * 5f;
        var mouse = UnityEngine.InputSystem.Mouse.current;
        if (mouse == null) return transform.position + Vector3.forward * 5f;
        Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());
        if (Physics.Raycast(ray, out var hit, 300f))
            return new Vector3(hit.point.x, transform.position.y, hit.point.z);
        float t = (transform.position.y - ray.origin.y) / ray.direction.y;
        Vector3 p = ray.origin + ray.direction * Mathf.Max(t, 0f);
        return new Vector3(p.x, transform.position.y, p.z);
    }

    void Fire()
    {
        Bullet b = null;
        foreach (var x in bullets) if (!x.active) { b = x; break; }
        if (b == null) return;
        lastFireTime = Time.time;
        float spread = Random.Range(-spreadDeg, spreadDeg) * Mathf.Deg2Rad;
        Vector3 dir = new Vector3(aimDir.x, 0f, aimDir.y);
        dir = Quaternion.Euler(0f, spread * Mathf.Rad2Deg, 0f) * dir;
        b.go.SetActive(true);
        b.go.transform.position = muzzle.position;
        b.go.transform.rotation = Quaternion.LookRotation(dir);
        var tr = b.go.GetComponent<TrailRenderer>();
        if (tr != null) tr.Clear();
        b.dir = dir.normalized;
        b.life = bulletLife;
        b.active = true;
        shotCount++;
        flashTimer = 0.05f;
        flashQuad.SetActive(true);
        flashLight.intensity = 7f;
        if (shotCount % 10 == 1) Debug.Log("[Shooter] ates #" + shotCount);
    }


    void SpawnSpark(Vector3 pos)
    {
        for (int i = 0; i < sparks.Length; i++)
        {
            if (sparkLife[i] > 0f) continue;
            sparks[i].transform.position = pos;
            sparks[i].SetActive(true);
            sparkLife[i] = 0.14f;
            return;
        }
    }

    void Update()
    {
        Vector3 ap = AimPoint();
        Vector3 toAim = ap - transform.position;
        toAim.y = 0f;
        if (toAim.sqrMagnitude > 0.04f) aimDir = new Vector2(toAim.x, toAim.z).normalized;
        if (debugAimEnemy)
        {
            var e = FindFirstObjectByType<EnemyController>();
            if (e != null && !e.isDead)
            {
                Vector3 te = e.transform.position - transform.position; te.y = 0f;
                if (te.sqrMagnitude > 0.01f) aimDir = new Vector2(te.x, te.z).normalized;
            }
        }

        float yaw = Mathf.Atan2(aimDir.x, aimDir.y) * Mathf.Rad2Deg;
        gunPivot.localRotation = Quaternion.Euler(0f, yaw, 0f);
        if (Camera.main != null)
        {
            flashQuad.transform.rotation = Camera.main.transform.rotation;
            foreach (var s in sparks) if (s.activeSelf) s.transform.rotation = Camera.main.transform.rotation;
        }

        fireTimer -= Time.deltaTime;
        var mouse = UnityEngine.InputSystem.Mouse.current;
        var kb = UnityEngine.InputSystem.Keyboard.current;
        bool firing = debugFire
            || (mouse != null && mouse.leftButton.isPressed)
            || (kb != null && kb.jKey.isPressed);
        if (firing && fireTimer <= 0f) { Fire(); fireTimer = fireInterval; }

        // Yon: ates ederken nisana, degilken hareket yonune bak
        if (ac != null)
        {
            ac.aimDir = aimDir;
            ac.useAimFacing = firing || (Time.time - lastFireTime < 0.6f);
        }

        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f) { flashQuad.SetActive(false); flashLight.intensity = 0f; }
        }

        foreach (var b in bullets)
        {
            if (!b.active) continue;
            b.life -= Time.deltaTime;
            Vector3 from = b.go.transform.position;
            float step = bulletSpeed * Time.deltaTime;
            if (Physics.Raycast(from, b.dir, out var hit, step + 0.1f))
            {
                SpawnSpark(hit.point);
                var ec = hit.collider.GetComponentInParent<EnemyController>();
                if (ec != null && !ec.isDead) ec.TakeDamage(bulletDamage, from, 0.6f);
                Debug.Log("[Shooter] isabet: " + hit.collider.gameObject.name);
                b.active = false;
                b.go.SetActive(false);
                continue;
            }
            b.go.transform.position = from + b.dir * step;
            if (b.life <= 0f) { b.active = false; b.go.SetActive(false); }
        }
        for (int i = 0; i < sparks.Length; i++)
        {
            if (sparkLife[i] <= 0f) continue;
            sparkLife[i] -= Time.deltaTime;
            if (sparkLife[i] <= 0f) sparks[i].SetActive(false);
        }
    }


    void OnGUI()
    {
        var mouse = UnityEngine.InputSystem.Mouse.current;
        if (mouse == null) return;
        Vector2 m = mouse.position.ReadValue();
        float y = Screen.height - m.y;
        GUI.color = new Color(1f, 0.85f, 0.4f, 0.95f);
        GUI.DrawTexture(new Rect(m.x - 9, y - 1, 18, 2), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(m.x - 1, y - 9, 2, 18), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}


