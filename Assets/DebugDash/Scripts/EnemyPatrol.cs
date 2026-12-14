using UnityEngine;

// Bug: patrulha para frente e para trás, vira nas paredes e nas bordas. Pode ser derrotado pulando em cima.
public class EnemyPatrol : MonoBehaviour
{
    public float speed = 1.8f;
    int dir = -1;
    Rigidbody2D rb;
    SpriteRenderer sr;
    bool dead;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        if (dead) return;
        Vector2 p = rb.position;
        bool wall = Solid.At(p + new Vector2(dir * 0.6f, 0.05f));
        bool edge = !Solid.At(p + new Vector2(dir * 0.6f, -0.65f));
        if (wall || edge) dir = -dir;
        rb.SetVel(new Vector2(dir * speed, 0f));
        sr.flipX = dir < 0;
    }

    void OnTriggerEnter2D(Collider2D other) { Touch(other); }
    void OnTriggerStay2D(Collider2D other) { Touch(other); }

    void Touch(Collider2D other)
    {
        if (dead) return;
        PlayerController p = other.GetComponent<PlayerController>();
        if (p == null) return;
        Rigidbody2D prb = other.attachedRigidbody;
        bool stomp = prb != null && prb.GetVel().y < -0.5f && other.bounds.min.y > transform.position.y - 0.1f;
        if (stomp)
        {
            Kill();
            p.Bounce();
        }
        else
        {
            p.Hurt(transform.position.x);
        }
    }

    void Kill()
    {
        dead = true;
        GameManager.PlaySfx("stomp");
        if (GameManager.Instance != null) GameManager.Instance.AddScore(200);
        Effects.Burst(transform.position, new Color(1f, 0.8f, 0.25f), 10);
        Destroy(gameObject);
    }
}
