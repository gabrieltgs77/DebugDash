using UnityEngine;

// Faísca de feedback visual (coleta de itens, dano, inimigo derrotado).
public class SparkFx : MonoBehaviour
{
    public Vector2 vel;
    public float life = 0.45f;
    float t;
    SpriteRenderer sr;
    Color baseColor;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
    }

    void Update()
    {
        t += Time.deltaTime;
        transform.position += (Vector3)(vel * Time.deltaTime);
        vel *= 0.93f;
        float k = Mathf.Clamp01(t / life);
        transform.localScale = Vector3.one * Mathf.Lerp(0.18f, 0.02f, k);
        sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, 1f - k);
        if (t >= life) Destroy(gameObject);
    }
}
