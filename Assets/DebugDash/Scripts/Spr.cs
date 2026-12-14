using UnityEngine;

// Funções de apoio: carregar sprites, criar SpriteRenderers e fonte de texto.
public static class Spr
{
    static Material mat;
    static Sprite white;
    static Font uiFont;

    public static Material Mat
    {
        get
        {
            if (mat == null) mat = new Material(Shader.Find("Sprites/Default"));
            return mat;
        }
    }

    public static Sprite White
    {
        get
        {
            if (white == null)
            {
                Texture2D t = Texture2D.whiteTexture;
                white = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), t.width);
            }
            return white;
        }
    }

    public static Font UIFont
    {
        get
        {
            if (uiFont == null)
            {
                uiFont = Font.CreateDynamicFontFromOSFont(new string[] { "Arial", "Segoe UI", "Verdana" }, 32);
            }
            return uiFont;
        }
    }

    public static Sprite Load(string name)
    {
        Sprite s = Resources.Load<Sprite>("Sprites/" + name);
        if (s == null) Debug.LogError("Sprite não encontrado: " + name + " (rode o menu Debug Dash > 1 - Construir Jogo)");
        return s;
    }

    public static SpriteRenderer Add(GameObject go, Sprite sprite, int order)
    {
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        return sr;
    }
}
