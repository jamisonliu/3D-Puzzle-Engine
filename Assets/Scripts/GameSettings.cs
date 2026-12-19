public enum ClearMode
{
    LayersOnly,
    LinesOnly
}

public static class GameSettings
{
    public static bool spawnI = true;
    public static bool spawnJ = true;
    public static bool spawnL = true;
    public static bool spawnO = true;
    public static bool spawnS = true;
    public static bool spawnT = true;
    public static bool spawnZ = true;

    public static ClearMode clearMode = ClearMode.LayersOnly;

    public static int finalScore = 0;
}