using System;

// Pure layout rules: independent of frame rate, Unity's global RNG, and world origin.
public static class EndlessLayout
{
    public const float Length = 24;
    public const float MaximumGap = 1.8f;
    public struct Section
    {
        public float gapStart, gapWidth;
        public long level;
        public int enemies, decoration;
        public bool bridge, platform, hazard, health;
        public bool boss;
        public float speed, enemyHealth, damage, chargeDelay;
        public string Signature => level + ":" + gapStart + ":" + gapWidth + ":" + enemies + ":" + decoration + ":" + bridge + ":" + platform + ":" + hazard + ":" + health + ":" + speed + ":" + enemyHealth + ":" + damage + ":" + chargeDelay + ":" + boss;
    }
    static uint Next(ref uint state) { state ^= state << 13; state ^= state >> 17; state ^= state << 5; return state; }
    public enum RouteKind { None, Overpass, Lift, Shuttle, Supply }
    public static RouteKind RouteFor(int seed,long index)
    {
        if(index<=0)return RouteKind.None;
        uint state=unchecked((uint)seed ^ (uint)index*1597334677u ^ (uint)(index>>32) ^ 0x85ebca6bu);
        if(state==0)state=1;
        return (RouteKind)(1+Next(ref state)%4);
    }
    public static int SplitChanceForLevel(long level) => level<3?0:18+(int)Math.Min(11,level-3)*2;
    public static bool SplitsOnDeath(int seed,long index,int slot)
    {
        uint state=unchecked((uint)seed ^ (uint)index*3812015801u ^ (uint)(index>>32) ^ (uint)(slot+1)*958282023u ^ 0xa511e9b3u);
        if(state==0)state=1;
        return Next(ref state)%100<SplitChanceForLevel(EndlessProgression.LevelForSection(index));
    }
    public static int EnemyVariant(int seed,long index,int slot,int count)
    {
        uint state=unchecked((uint)seed ^ (uint)index*2246822519u ^ (uint)(slot+1)*3266489917u ^ 0x27d4eb2du);if(state==0)state=1;
        return (int)(Next(ref state)%(uint)Math.Max(1,count));
    }
    public static Section Generate(int seed, long index)
    {
        uint state = unchecked((uint)seed ^ (uint)index * 747796405u ^ (uint)(index >> 32) ^ 2891336453u);
        if (state == 0) state = 1;
        var s = new Section();
        s.level = EndlessProgression.LevelForSection(index);
        var difficulty = new EndlessProgression.Difficulty(s.level);
        bool opening = index % EndlessProgression.SectionsPerLevel == 0;
        s.decoration = (int)(Next(ref state) % 4);
        s.platform = index > 0 && Next(ref state) % 3 == 0;
        s.gapStart = 10 + (Next(ref state) % 100) / 100f;
        s.gapWidth = index > 1 && !opening && Next(ref state) % 100 < 60 + 20 * difficulty.pressure
            ? 1.1f + (Next(ref state) % 101) / 500f + 0.5f * difficulty.pressure : 0;
        s.bridge = s.gapWidth > 0 && Next(ref state) % 100 < 50 - 30 * difficulty.pressure;
        s.hazard = index > 2 && !opening && s.gapWidth == 0 && Next(ref state) % 100 < 20 + 30 * difficulty.pressure;
        s.health = index > 0 && index % 2 == 0;
        s.enemies = index <= 0 ? 0 : difficulty.enemies;
        s.speed = difficulty.speed;
        s.enemyHealth = difficulty.health;
        s.damage = difficulty.damage;
        s.chargeDelay = difficulty.chargeDelay;
        s.boss=index>=0 && (index+1)%EndlessProgression.SectionsPerLevel==0;
        if(s.boss){s.gapWidth=0;s.bridge=false;s.hazard=false;s.platform=false;s.enemies=0;s.health=true;}
        else if(index>0 && index%3==2 && s.level>=2)s.enemies=Math.Min(3,s.enemies+1);
        return s;
    }
    public static bool IsTraversable(Section s, float speed, float jumpVelocity, float gravity)
    {
        if (speed <= 0 || jumpVelocity <= 0 || gravity <= 0) return false;
        float range = speed * 2 * jumpVelocity / gravity;
        return s.gapStart >= 8 && s.gapStart + s.gapWidth <= 14
            && s.gapWidth >= 0 && s.gapWidth <= MaximumGap + 0.001f
            && (s.bridge || s.gapWidth == 0 || s.gapWidth + 1.4f < range * 0.7f)
            && s.enemies >= 0 && s.enemies <= 3 && s.speed <= 3.5f
            && !(s.hazard && s.gapWidth > 0);
    }
}
