using UnityEngine;


public class Bullet : MonoBehaviour
{

    public Vector3 dir = Vector3.forward;
    public float speed = 14f;
    public float damage = 14f;
    public float life = 2f;
    float t;
    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        transform.position += dir * speed * dt;
        t += dt;
        if (t > life) { Destroy(gameObject); return; }
        foreach (var e in FindObjectsByType<EnemyController>(FindObjectsSortMode.None))
        {
            if (e == null || e.isDead) continue;
            Vector3 to = e.transform.position - transform.position; to.y = 0f;
            if (to.magnitude < 0.6f)
            {
                e.TakeDamage(damage, transform.position - dir, 0.45f);
                Debug.Log("[Bullet] Hit enemy dmg=" + damage);
                Destroy(gameObject);
                return;
            }
        }
    }
    public static void Fire(Vector3 from, Vector3 dir, float damage, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Bullet";
        var col = go.GetComponent<Collider>();
        if (col != null) Destroy(col);
        go.transform.position = from;
        go.transform.localScale = Vector3.one * 0.22f;
        var r = go.GetComponent<Renderer>();
        if (r != null) r.material.color = color;
        var p = go.AddComponent<Bullet>();
        p.dir = dir.normalized;
        p.damage = damage;
    }
    // Use this for initialization
    void Start() {

    }

    // Update is called once per frame
    void Update() {

    }

}
