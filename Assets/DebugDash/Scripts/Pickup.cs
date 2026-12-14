using UnityEngine;

// Itens coletáveis: Chip (pontos) e Patch (chave que abre a porta da fase).
public class Pickup : MonoBehaviour
{
    public enum Kind { Chip, Patch }
    public Kind kind;

    Vector3 basePos;
    float phase;
    bool taken;

    void Start()
    {
        basePos = transform.position;
        phase = Random.value * 6f;
    }

    void Update()
    {
        float t = Time.time * 3f + phase;
        transform.position = basePos + Vector3.up * Mathf.Sin(t) * 0.08f;
        if (kind == Kind.Chip)
        {
            Vector3 s = transform.localScale;
            s.x = Mathf.Lerp(0.55f, 1f, Mathf.Abs(Mathf.Cos(t * 0.7f)));
            transform.localScale = s;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (taken) return;
        if (other.GetComponent<PlayerController>() == null) return;
        taken = true;
        if (GameManager.Instance != null) GameManager.Instance.Collect(kind, transform.position);
        Destroy(gameObject);
    }
}
