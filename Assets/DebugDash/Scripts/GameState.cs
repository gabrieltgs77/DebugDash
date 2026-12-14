// Estado que sobrevive à troca de fases (pontos e vidas).
public static class GameState
{
    public const int MaxLevel = 3;
    public const int StartLives = 3;

    public static int lives = StartLives;
    public static int score = 0;
    public static int level = 1;
    public static int levelStartScore = 0;

    public static void NewGame()
    {
        lives = StartLives;
        score = 0;
        level = 1;
        levelStartScore = 0;
    }
}
