using UnityEngine;

// Porta de saída da fase. Só abre depois de coletar o PATCH.
public class ExitDoor : MonoBehaviour
{
    SpriteRenderer sr;
    Sprite closed, open;
    float cooldown;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        closed = Spr.Load("door_closed");
        open = Spr.Load("door_open");
    }

    void Update()
    {
        bool has = GameManager.Instance != null && GameManager.Instance.hasPatch;
        sr.sprite = has ? open : closed;
        if (cooldown > 0f) cooldown -= Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other) { Touch(other); }
    void OnTriggerStay2D(Collider2D other) { Touch(other); }

    void Touch(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.state != GameManager.State.Playing) return;
        if (gm.hasPatch)
        {
            gm.LevelComplete();
        }
        else if (cooldown <= 0f)
        {
            cooldown = 2f;
            gm.Message("A porta está trancada! Pegue o PATCH (disquete verde).", 2f);
            gm.Play("door_locked");
        }
    }
}
