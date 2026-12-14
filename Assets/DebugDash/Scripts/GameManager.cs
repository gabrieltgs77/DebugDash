using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Regras do jogo: pontos, vidas, itens, pausa, fim de fase, game over e vitória. Também toca áudio.
public class GameManager : MonoBehaviour
{
    public enum State { Playing, Paused, LevelDone, GameOver, Win }

    public static GameManager Instance;
    public State state = State.Playing;
    public int chipsCollected;
    public int chipsTotal;
    public bool hasPatch;

    Hud hud;
    AudioSource music, sfx;
    Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        music = gameObject.AddComponent<AudioSource>();
        music.loop = true;
        music.volume = 0.45f;
        music.clip = Load("music");
        sfx = gameObject.AddComponent<AudioSource>();
        sfx.volume = 0.9f;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Setup(PlayerController player, int chips, string levelName)
    {
        chipsTotal = chips;
        GameState.levelStartScore = GameState.score;
        GameObject h = new GameObject("HUD");
        hud = h.AddComponent<Hud>();
        hud.Build();
        hud.SetLevel(levelName);
        hud.SetScore(GameState.score);
        hud.SetLives(GameState.lives);
        hud.SetChips(0, chips);
        hud.SetPatch(false);
        hud.Message("Pegue o PATCH e leve até a porta!", 4f);
        if (music.clip != null) music.Play();
    }

    AudioClip Load(string n)
    {
        AudioClip c;
        if (!cache.TryGetValue(n, out c))
        {
            c = Resources.Load<AudioClip>("Audio/" + n);
            cache[n] = c;
        }
        return c;
    }

    public static void PlaySfx(string n)
    {
        if (Instance != null) Instance.Play(n);
    }

    public void Play(string n)
    {
        AudioClip c = Load(n);
        if (c != null && sfx != null) sfx.PlayOneShot(c);
    }

    public void Message(string text, float seconds)
    {
        if (hud != null) hud.Message(text, seconds);
    }

    public void AddScore(int amount)
    {
        GameState.score += amount;
        if (hud != null) hud.SetScore(GameState.score);
    }

    public void Collect(Pickup.Kind kind, Vector3 pos)
    {
        if (kind == Pickup.Kind.Chip)
        {
            chipsCollected++;
            AddScore(100);
            Play("chip");
            Effects.Burst(pos, new Color(0.2f, 0.95f, 1f));
            if (hud != null) hud.SetChips(chipsCollected, chipsTotal);
        }
        else
        {
            hasPatch = true;
            AddScore(300);
            Play("patch");
            Effects.Burst(pos, new Color(0.4f, 1f, 0.5f), 12);
            if (hud != null)
            {
                hud.SetPatch(true);
                hud.Message("PATCH coletado! Vá até a porta.", 3f);
            }
        }
    }

    // Retorna true se o jogador ainda tem vidas.
    public bool LoseLife()
    {
        if (state != State.Playing) return GameState.lives > 0;
        GameState.lives--;
        if (hud != null) hud.SetLives(GameState.lives);
        Play("hurt");
        if (GameState.lives <= 0)
        {
            state = State.GameOver;
            music.Stop();
            Play("gameover");
            hud.Banner("GAME OVER", "Pontuação: " + GameState.score + "\nENTER para tentar de novo");
            return false;
        }
        return true;
    }

    public void LevelComplete()
    {
        if (state != State.Playing) return;
        Play("win");
        int bonus = 500;
        string sub = "Chips: " + chipsCollected + "/" + chipsTotal;
        if (chipsCollected >= chipsTotal)
        {
            bonus += 1000;
            sub += "  -  PERFEITO! +1000";
        }
        AddScore(bonus);
        if (GameState.level >= GameState.MaxLevel)
        {
            state = State.Win;
            music.Stop();
            hud.Banner("VOCÊ CONSERTOU O DATA CENTER!", sub + "\nPontuação final: " + GameState.score + "\nENTER para voltar ao menu");
        }
        else
        {
            state = State.LevelDone;
            hud.Banner("FASE CONCLUÍDA!", sub + "\nPontuação: " + GameState.score);
            StartCoroutine(NextLevel());
        }
    }

    IEnumerator NextLevel()
    {
        yield return new WaitForSecondsRealtime(3f);
        GameState.level++;
        SceneManager.LoadScene("Level" + GameState.level);
    }

    void SetPause(bool pause)
    {
        state = pause ? State.Paused : State.Playing;
        Time.timeScale = pause ? 0f : 1f;
        if (pause)
        {
            hud.Banner("PAUSADO", "ESC para continuar  -  R para reiniciar a fase");
            music.Pause();
        }
        else
        {
            hud.HideBanner();
            music.UnPause();
        }
    }

    void Update()
    {
        if (state == State.Playing && GameInput.PausePressed) SetPause(true);
        else if (state == State.Paused && GameInput.PausePressed) SetPause(false);

        if ((state == State.Playing || state == State.Paused) && GameInput.RestartPressed)
        {
            Time.timeScale = 1f;
            GameState.score = GameState.levelStartScore;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        if (state == State.GameOver && GameInput.ConfirmPressed)
        {
            GameState.NewGame();
            SceneManager.LoadScene("Level1");
        }
        if (state == State.Win && GameInput.ConfirmPressed)
        {
            SceneManager.LoadScene("Menu");
        }
    }
}
