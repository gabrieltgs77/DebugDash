using UnityEngine;

// Robô BIT: andar, correr, pular (com coyote time), escalar escadas, levar dano e reaparecer.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 4.5f;
    public float runSpeed = 7.5f;
    public float jumpVelocity = 13f;
    public float climbSpeed = 3.5f;
    public float baseGravity = 3.2f;

    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;

    int ladderCount;
    bool climbing;
    bool grounded;
    float coyote;
    float jumpBuffer;
    float invulnerable;
    float inputX, inputY;
    bool wantRun, jumpHeld;
    Vector2 spawn;

    public void Init(Vector2 spawnPoint) { spawn = spawnPoint; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    bool Active()
    {
        GameManager gm = GameManager.Instance;
        return gm != null && gm.state == GameManager.State.Playing;
    }

    void Update()
    {
        bool active = Active();
        if (active)
        {
            inputX = (GameInput.Right ? 1f : 0f) - (GameInput.Left ? 1f : 0f);
            inputY = (GameInput.Up ? 1f : 0f) - (GameInput.Down ? 1f : 0f);
            wantRun = GameInput.Run;
            jumpHeld = GameInput.JumpHeld;
            if (GameInput.JumpPressed) jumpBuffer = 0.12f;
        }
        else
        {
            inputX = 0f; inputY = 0f; wantRun = false; jumpHeld = false;
        }
        if (jumpBuffer > 0f) jumpBuffer -= Time.deltaTime;

        if (inputX > 0.1f) sr.flipX = false;
        else if (inputX < -0.1f) sr.flipX = true;

        // piscar enquanto invulnerável
        if (invulnerable > 0f)
        {
            invulnerable -= Time.deltaTime;
            sr.enabled = invulnerable <= 0f || ((int)(Time.time * 20f) % 2 == 0);
        }
        else if (!sr.enabled) sr.enabled = true;

        // animações (Animator)
        if (anim != null && anim.runtimeAnimatorController != null)
        {
            anim.SetFloat("Speed", Mathf.Abs(rb.GetVel().x));
            anim.SetBool("Grounded", grounded);
            anim.SetBool("Climbing", climbing);
            anim.speed = (climbing && Mathf.Abs(rb.GetVel().y) < 0.1f) ? 0f : 1f;
        }

        // caiu no buraco
        if (active && transform.position.y < -4f) FallDeath();
    }

    bool CheckGround()
    {
        Vector2 p = new Vector2(rb.position.x, rb.position.y - 0.5f);
        Collider2D[] hits = Physics2D.OverlapBoxAll(p, new Vector2(0.6f, 0.12f), 0f);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].isTrigger) continue;
            if (hits[i].attachedRigidbody == rb) continue;
            return true;
        }
        return false;
    }

    void FixedUpdate()
    {
        grounded = CheckGround();
        if (grounded) coyote = 0.1f; else coyote -= Time.fixedDeltaTime;

        // escadas
        if (!climbing && ladderCount > 0 && (inputY > 0.5f || (inputY < -0.5f && !grounded))) EnterClimb();

        if (climbing)
        {
            if (ladderCount == 0 || (grounded && inputY < -0.5f))
            {
                ExitClimb();
            }
            else if (jumpBuffer > 0f)
            {
                ExitClimb();
                rb.SetVel(new Vector2(inputX * walkSpeed, jumpVelocity * 0.75f));
                jumpBuffer = 0f;
                GameManager.PlaySfx("jump");
                return;
            }
            else
            {
                rb.SetVel(new Vector2(inputX * 2f, inputY * climbSpeed));
                return;
            }
        }

        // movimento normal
        Vector2 v = rb.GetVel();
        float target = inputX * (wantRun ? runSpeed : walkSpeed);
        float accel = grounded ? 70f : 45f;
        float vx = Mathf.MoveTowards(v.x, target, accel * Time.fixedDeltaTime);
        float vy = v.y;

        if (jumpBuffer > 0f && coyote > 0f)
        {
            vy = jumpVelocity;
            jumpBuffer = 0f;
            coyote = 0f;
            GameManager.PlaySfx("jump");
        }

        // pulo variável: soltar o botão corta o pulo
        if (vy > 0.1f && !jumpHeld) rb.gravityScale = baseGravity * 2f;
        else if (vy < -0.1f) rb.gravityScale = baseGravity * 1.25f;
        else rb.gravityScale = baseGravity;

        vy = Mathf.Max(vy, -18f);
        rb.SetVel(new Vector2(vx, vy));
    }

    void EnterClimb()
    {
        climbing = true;
        rb.gravityScale = 0f;
        rb.SetVel(Vector2.zero);
    }

    void ExitClimb()
    {
        climbing = false;
        rb.gravityScale = baseGravity;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Ladder>() != null) ladderCount++;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<Ladder>() != null) ladderCount = Mathf.Max(0, ladderCount - 1);
    }

    // Retorna true se o dano foi aplicado.
    public bool Hurt(float fromX)
    {
        if (invulnerable > 0f || !Active()) return false;
        bool alive = GameManager.Instance.LoseLife();
        Effects.Burst(transform.position, new Color(1f, 0.35f, 0.3f), 10);
        if (!alive)
        {
            rb.SetVel(new Vector2(0f, 8f));
            return true;
        }
        invulnerable = 1.6f;
        if (climbing) ExitClimb();
        float dir = transform.position.x >= fromX ? 1f : -1f;
        rb.SetVel(new Vector2(dir * 5f, 10f));
        return true;
    }

    void FallDeath()
    {
        bool alive = GameManager.Instance.LoseLife();
        if (!alive) { rb.SetVel(Vector2.zero); rb.gravityScale = 0f; return; }
        climbing = false;
        ladderCount = 0;
        rb.gravityScale = baseGravity;
        rb.SetVel(Vector2.zero);
        rb.position = spawn;
        transform.position = spawn;
        invulnerable = 1.6f;
    }

    // Quando o jogador pisa num inimigo.
    public void Bounce()
    {
        rb.SetVel(new Vector2(rb.GetVel().x, 10f));
        coyote = 0f;
    }
}
