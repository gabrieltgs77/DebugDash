using UnityEngine;
using UnityEngine.UI;

// Interface do jogo (HUD): vidas, chips, patch, pontos, nome da fase, mensagens e telas de aviso.
public class Hud : MonoBehaviour
{
    Text scoreText, livesText, chipsText, levelText, msgText, bannerTitle, bannerSub;
    Image patchIcon;
    GameObject banner;
    float msgTimer;

    public static Text MakeText(Transform parent, string n, int size, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 sd, TextAnchor al)
    {
        GameObject go = new GameObject(n, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = pivot;
        rt.anchoredPosition = pos; rt.sizeDelta = sd;
        Text t = go.AddComponent<Text>();
        t.font = Spr.UIFont;
        t.fontSize = size;
        t.alignment = al;
        t.color = Color.white;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        Outline o = go.AddComponent<Outline>();
        o.effectColor = new Color(0f, 0f, 0f, 0.9f);
        o.effectDistance = new Vector2(3f, -3f);
        return t;
    }

    public static Image MakeIcon(Transform parent, string n, Sprite s, Vector2 anchor, Vector2 pivot, Vector2 pos, float size)
    {
        GameObject go = new GameObject(n, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = pivot;
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(size, size);
        Image img = go.AddComponent<Image>();
        img.sprite = s;
        img.preserveAspect = true;
        img.raycastTarget = false;
        return img;
    }

    public static Transform MakeCanvas(GameObject host)
    {
        Canvas canvas = host.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler sc = host.AddComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1920f, 1080f);
        sc.matchWidthOrHeight = 0.5f;
        return host.transform;
    }

    public void Build()
    {
        Transform root = MakeCanvas(gameObject);
        Vector2 tl = new Vector2(0f, 1f);
        Vector2 tc = new Vector2(0.5f, 1f);
        Vector2 tr = new Vector2(1f, 1f);
        Vector2 bc = new Vector2(0.5f, 0f);

        MakeIcon(root, "LifeIcon", Spr.Load("player_idle0"), tl, tl, new Vector2(30f, -20f), 72f);
        livesText = MakeText(root, "Lives", 52, tl, tl, new Vector2(105f, -30f), new Vector2(160f, 60f), TextAnchor.UpperLeft);
        MakeIcon(root, "ChipIcon", Spr.Load("chip"), tl, tl, new Vector2(270f, -20f), 72f);
        chipsText = MakeText(root, "Chips", 52, tl, tl, new Vector2(345f, -30f), new Vector2(220f, 60f), TextAnchor.UpperLeft);
        patchIcon = MakeIcon(root, "PatchIcon", Spr.Load("patch"), tl, tl, new Vector2(560f, -20f), 72f);
        levelText = MakeText(root, "Level", 40, tc, tc, new Vector2(120f, -30f), new Vector2(900f, 60f), TextAnchor.UpperCenter);
        scoreText = MakeText(root, "Score", 52, tr, tr, new Vector2(-30f, -30f), new Vector2(520f, 60f), TextAnchor.UpperRight);
        msgText = MakeText(root, "Message", 44, bc, bc, new Vector2(0f, 90f), new Vector2(1600f, 70f), TextAnchor.LowerCenter);
        msgText.color = new Color(1f, 0.92f, 0.35f);

        banner = new GameObject("Banner", typeof(RectTransform));
        banner.transform.SetParent(root, false);
        RectTransform brt = (RectTransform)banner.transform;
        brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one;
        brt.offsetMin = Vector2.zero; brt.offsetMax = Vector2.zero;
        Image bg = banner.AddComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.72f);
        bg.raycastTarget = false;
        Vector2 c = new Vector2(0.5f, 0.5f);
        bannerTitle = MakeText(banner.transform, "Title", 90, c, c, new Vector2(0f, 90f), new Vector2(1700f, 120f), TextAnchor.MiddleCenter);
        bannerSub = MakeText(banner.transform, "Sub", 48, c, c, new Vector2(0f, -70f), new Vector2(1700f, 220f), TextAnchor.UpperCenter);
        banner.SetActive(false);
    }

    public void SetScore(int s) { scoreText.text = "PONTOS " + s.ToString("D6"); }
    public void SetLives(int l) { livesText.text = "x " + Mathf.Max(0, l); }
    public void SetChips(int a, int b) { chipsText.text = a + " / " + b; }
    public void SetLevel(string n) { levelText.text = n; }
    public void SetPatch(bool has) { patchIcon.color = has ? Color.white : new Color(1f, 1f, 1f, 0.25f); }

    public void Message(string t, float seconds)
    {
        msgText.text = t;
        msgTimer = seconds;
    }

    public void Banner(string title, string sub)
    {
        bannerTitle.text = title;
        bannerSub.text = sub;
        banner.SetActive(true);
    }

    public void HideBanner() { banner.SetActive(false); }

    void Update()
    {
        if (msgTimer > 0f)
        {
            msgTimer -= Time.unscaledDeltaTime;
            if (msgTimer <= 0f) msgText.text = "";
        }
    }
}
