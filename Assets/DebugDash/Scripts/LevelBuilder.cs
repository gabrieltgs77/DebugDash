using UnityEngine;

// Lê o mapa em texto da fase (LevelData) e monta tudo na cena: chão, escadas, itens, inimigos, porta, jogador e câmera.
public class LevelBuilder : MonoBehaviour
{
    public int levelIndex = 1;

    string[] map;
    int W, H;
    int chipsInLevel;
    Vector2 spawn;
    Transform root;

    Vector2 Cell(int r, int c) { return new Vector2(c, H - 1 - r); }
    bool IsSolid(int r, int c) { return r >= 0 && r < H && c >= 0 && c < W && map[r][c] == '#'; }

    void Start() { Build(); }

    void Build()
    {
        GameState.level = levelIndex;
        map = LevelData.Maps[levelIndex - 1];
        H = map.Length;
        W = map[0].Length;
        root = new GameObject("LevelRoot").transform;

        BuildBackground();
        BuildSolids();
        BuildLadders();
        BuildObjects();
        PlayerController player = BuildPlayer();
        SetupCamera(player);

        GameObject gmGo = new GameObject("GameManager");
        GameManager gm = gmGo.AddComponent<GameManager>();
        gm.Setup(player, chipsInLevel, LevelData.Names[levelIndex - 1]);
    }

    void BuildBackground()
    {
        GameObject go = new GameObject("Background");
        go.transform.SetParent(root, false);
        go.transform.position = new Vector3((W - 1) * 0.5f, (H - 1) * 0.5f, 0f);
        SpriteRenderer sr = Spr.Add(go, Spr.Load("bg_rack"), -100);
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(W + 6, H + 4);
    }

    void BuildSolids()
    {
        Sprite top = Spr.Load("tile_top");
        Sprite fill = Spr.Load("tile_fill");
        for (int r = 0; r < H; r++)
        {
            int c = 0;
            while (c < W)
            {
                if (map[r][c] != '#') { c++; continue; }
                int c0 = c;
                while (c < W && map[r][c] == '#') c++;
                int len = c - c0;
                GameObject go = new GameObject("Solid");
                go.transform.SetParent(root, false);
                go.transform.position = new Vector3((c0 + c - 1) * 0.5f, H - 1 - r, 0f);
                BoxCollider2D bc = go.AddComponent<BoxCollider2D>();
                bc.size = new Vector2(len, 1f);
                go.AddComponent<Solid>();
                for (int k = c0; k < c; k++)
                {
                    GameObject t = new GameObject("tile");
                    t.transform.SetParent(go.transform, false);
                    t.transform.position = new Vector3(k, H - 1 - r, 0f);
                    Spr.Add(t, IsSolid(r - 1, k) ? fill : top, 0);
                }
            }
        }
    }

    void BuildLadders()
    {
        Sprite spr = Spr.Load("ladder");
        for (int c = 0; c < W; c++)
        {
            int r = 0;
            while (r < H)
            {
                if (map[r][c] != 'H') { r++; continue; }
                int r0 = r;
                while (r < H && map[r][c] == 'H') r++;
                int len = r - r0;
                GameObject go = new GameObject("Ladder");
                go.transform.SetParent(root, false);
                float yMid = ((H - 1 - r0) + (H - 1 - (r - 1))) * 0.5f;
                go.transform.position = new Vector3(c, yMid, 0f);
                BoxCollider2D bc = go.AddComponent<BoxCollider2D>();
                bc.isTrigger = true;
                bc.size = new Vector2(0.5f, len);
                go.AddComponent<Ladder>();
                for (int k = r0; k < r; k++)
                {
                    GameObject t = new GameObject("rung");
                    t.transform.SetParent(go.transform, false);
                    t.transform.position = new Vector3(c, H - 1 - k, 0f);
                    Spr.Add(t, spr, -1);
                }
            }
        }
    }

    void BuildObjects()
    {
        for (int r = 0; r < H; r++)
        {
            for (int c = 0; c < W; c++)
            {
                char ch = map[r][c];
                Vector2 pos = Cell(r, c);
                switch (ch)
                {
                    case 'P': spawn = pos + new Vector2(0f, 0.05f); break;
                    case 'c': MakePickup(pos, Pickup.Kind.Chip, "chip", 0.35f); chipsInLevel++; break;
                    case 'K': MakePickup(pos, Pickup.Kind.Patch, "patch", 0.4f); break;
                    case '^': MakeSpikes(pos); break;
                    case 'E': MakeEnemy(pos); break;
                    case 'X': MakeDoor(pos); break;
                }
            }
        }
    }

    void MakePickup(Vector2 pos, Pickup.Kind kind, string spriteName, float radius)
    {
        GameObject go = new GameObject(kind == Pickup.Kind.Chip ? "Chip" : "Patch");
        go.transform.SetParent(root, false);
        go.transform.position = pos;
        Spr.Add(go, Spr.Load(spriteName), 5);
        CircleCollider2D cc = go.AddComponent<CircleCollider2D>();
        cc.isTrigger = true;
        cc.radius = radius;
        Pickup p = go.AddComponent<Pickup>();
        p.kind = kind;
    }

    void MakeSpikes(Vector2 pos)
    {
        GameObject go = new GameObject("Spikes");
        go.transform.SetParent(root, false);
        go.transform.position = pos;
        Spr.Add(go, Spr.Load("spikes"), 3);
        BoxCollider2D bc = go.AddComponent<BoxCollider2D>();
        bc.isTrigger = true;
        bc.size = new Vector2(0.8f, 0.5f);
        bc.offset = new Vector2(0f, -0.22f);
        go.AddComponent<Hazard>();
    }

    void MakeEnemy(Vector2 pos)
    {
        GameObject go = new GameObject("Bug");
        go.transform.SetParent(root, false);
        go.transform.position = pos;
        Spr.Add(go, Spr.Load("enemy_walk0"), 8);
        Animator an = go.AddComponent<Animator>();
        an.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animations/Enemy");
        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        BoxCollider2D bc = go.AddComponent<BoxCollider2D>();
        bc.isTrigger = true;
        bc.size = new Vector2(0.8f, 0.7f);
        bc.offset = new Vector2(0f, -0.15f);
        go.AddComponent<EnemyPatrol>();
    }

    void MakeDoor(Vector2 pos)
    {
        GameObject go = new GameObject("ExitDoor");
        go.transform.SetParent(root, false);
        go.transform.position = pos + new Vector2(0f, 0.5f);
        Spr.Add(go, Spr.Load("door_closed"), 2);
        BoxCollider2D bc = go.AddComponent<BoxCollider2D>();
        bc.isTrigger = true;
        bc.size = new Vector2(0.9f, 2f);
        go.AddComponent<ExitDoor>();
    }

    PlayerController BuildPlayer()
    {
        GameObject go = new GameObject("Player");
        go.transform.position = spawn;
        Spr.Add(go, Spr.Load("player_idle0"), 10);
        Animator an = go.AddComponent<Animator>();
        an.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Animations/Player");
        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3.2f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        CapsuleCollider2D cap = go.AddComponent<CapsuleCollider2D>();
        cap.size = new Vector2(0.7f, 0.95f);
        cap.direction = CapsuleDirection2D.Vertical;
        PhysicsMaterial2D pm = new PhysicsMaterial2D("SemAtrito");
        pm.friction = 0f;
        pm.bounciness = 0f;
        cap.sharedMaterial = pm;
        PlayerController pc = go.AddComponent<PlayerController>();
        pc.Init(spawn);
        return pc;
    }

    void SetupCamera(PlayerController player)
    {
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
        CameraFollow cf = cam.GetComponent<CameraFollow>();
        if (cf == null) cf = cam.gameObject.AddComponent<CameraFollow>();
        cf.Setup(player.transform, -0.5f, W - 0.5f, (H - 1) * 0.5f);
    }
}
