using System;

public static class EndlessProgression
{
    public const int SectionsPerLevel = 4;
    public const double LevelLength = EndlessLayout.Length * SectionsPerLevel;
    public const float StartX = 3;

    public static long LevelForSection(long section) => Math.Max(0, section) / SectionsPerLevel + 1;
    public static long LevelForDistance(double distance)
    {
        double completed = Math.Floor(Math.Max(0, distance) / LevelLength);
        return completed >= long.MaxValue - 1 ? long.MaxValue : (long)completed + 1;
    }
    public static double DistanceInLevel(double distance) => Math.Max(0, distance) % LevelLength;
    public static float Progress(double distance) => (float)(DistanceInLevel(distance) / LevelLength);
    public static string Region(long level)
    {
        switch ((level - 1) % 4)
        {
            case 0: return "SUNRISE REACH";
            case 1: return "RUST CANYON";
            case 2: return "STORM FRONTIER";
            default: return "DEEP OUTLANDS";
        }
    }
    public readonly struct Difficulty
    {
        public readonly float pressure, speed, health, damage, chargeDelay;
        public readonly int enemies;
        public Difficulty(long level)
        {
            level = Math.Max(1, level);
            pressure = (float)(1 - 1 / (1 + 0.12 * (level - 1)));
            speed = 1.4f + 2.1f * pressure;
            health = 50 + 6 * (float)Math.Log(level, 2);
            damage = 10 + 15 * pressure;
            chargeDelay = 0.6f - 0.35f * pressure;
            enemies = (int)Math.Min(3, 1 + (level - 1) / 3);
        }
    }
}
