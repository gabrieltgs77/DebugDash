using UnityEngine;

public static class Effects
{
    public static void Burst(Vector2 pos, Color color, int count = 8)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("fx");
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * 0.18f;
            SpriteRenderer sr = Spr.Add(go, Spr.White, 30);
            sr.color = color;
            SparkFx fx = go.AddComponent<SparkFx>();
            float a = (360f / count * i + Random.Range(-15f, 15f)) * Mathf.Deg2Rad;
            fx.vel = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Random.Range(2f, 4.5f);
        }
    }
}
