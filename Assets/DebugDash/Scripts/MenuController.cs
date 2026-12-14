using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Tela inicial: título, história, controles. ENTER inicia o jogo.
public class MenuController : MonoBehaviour
{
    Text pressText;

    void Start()
    {
        Time.timeScale = 1f;
        GameState.NewGame();

        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject cg = new GameObject("Main Camera");
            cg.tag = "MainCamera";
            cam = cg.AddComponent<Camera>();
            cg.AddComponent<AudioListener>();
        }
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.04f, 0.05f, 0.11f);
        cam.transform.position = new Vector3(0f, 0f, -10f);

        // fundo e personagens decorativos
        GameObject bg = new GameObject("Background");
        SpriteRenderer bgr = Spr.Add(bg, Spr.Load("bg_rack"), -100);
        bgr.drawMode = SpriteDrawMode.Tiled;
        bgr.size = new Vector2(40f, 24f);
        MakeDeco("player_idle0", new Vector3(-6.5f, -2.2f, 0f), 5f, false);
        MakeDeco("enemy_walk0", new Vector3(6.5f, -2.4f, 0f), 4f, true);
        MakeDeco("chip", new Vector3(-8.5f, 0f, 0f), 2f, false);
        MakeDeco("patch", new Vector3(8.5f, 0.2f, 0f), 2f, false);

        // música
        AudioClip clip = Resources.Load<AudioClip>("Audio/music");
        if (clip != null)
        {
            AudioSource src = gameObject.AddComponent<AudioSource>();
            src.clip = clip;
            src.loop = true;
            src.volume = 0.45f;
            src.Play();
        }

        // interface
        GameObject ui = new GameObject("MenuUI");
        Transform root = Hud.MakeCanvas(ui);
        Vector2 c = new Vector2(0.5f, 0.5f);
        Text title = Hud.MakeText(root, "Title", 150, c, c, new Vector2(0f, 330f), new Vector2(1700f, 200f), TextAnchor.MiddleCenter);
        title.color = new Color(0.31f, 0.76f, 0.97f);
        Hud.MakeText(root, "Story", 40, c, c, new Vector2(0f, 190f), new Vector2(1700f, 140f), TextAnchor.UpperCenter).text =
            "O data center inteiro caiu! O robô técnico BIT precisa consertar 3 salas.\nEm cada sala, pegue o PATCH (disquete verde) e leve até a porta.\nCuidado com os bugs e com os espinhos!";
        Hud.MakeText(root, "Controls", 38, c, c, new Vector2(0f, -60f), new Vector2(1700f, 240f), TextAnchor.UpperCenter).text =
            "A / D ou setas  -  andar          SHIFT  -  correr          ESPAÇO  -  pular\nW / S ou setas  -  subir e descer escadas\nPule em cima dos bugs para derrotá-los   |   ESC  -  pausar   |   R  -  reiniciar a fase";
        pressText = Hud.MakeText(root, "Press", 64, c, c, new Vector2(0f, -330f), new Vector2(1700f, 100f), TextAnchor.MiddleCenter);
        pressText.text = "PRESSIONE ENTER PARA JOGAR";
        pressText.color = new Color(1f, 0.92f, 0.35f);
        Text credits = Hud.MakeText(root, "Credits", 28, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 25f), new Vector2(1800f, 50f), TextAnchor.LowerCenter);
        credits.text = "Debug Dash  -  Game Development  -  UniFECAF  -  Arte, sons e código criados para este projeto";
        credits.color = new Color(0.75f, 0.8f, 0.9f);
    }

    void MakeDeco(string spriteName, Vector3 pos, float scale, bool flip)
    {
        GameObject go = new GameObject(spriteName);
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * scale;
        SpriteRenderer sr = Spr.Add(go, Spr.Load(spriteName), 1);
        sr.flipX = flip;
    }

    void Update()
    {
        if (pressText != null)
        {
            float a = 0.55f + 0.45f * Mathf.Sin(Time.time * 4f);
            Color col = pressText.color;
            col.a = a;
            pressText.color = col;
        }
        if (GameInput.ConfirmPressed)
        {
            GameState.NewGame();
            SceneManager.LoadScene("Level1");
        }
        if (GameInput.PausePressed) Application.Quit();
    }
}
