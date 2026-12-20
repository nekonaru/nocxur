using System;

namespace Nocxur.Presentation
{
    [Serializable]
    public class RestoreWeapon { public string id; public int level; public bool evolved; }

    [Serializable]
    public class RestoreRelic { public string id; public int grade; }

    [Serializable]
    public class RestoreSnapshot
    {
        public int version = 1;
        public string character, area, trial;
        public int seed;
        public float time;
        public int level, xp, kills, runCoins, mana;
        public float hp, x, y;
        public RestoreWeapon[] weapons;
        public string[] passiveIds;
        public int[] passiveLevels;
        public RestoreRelic[] relics;
        public string[] elitesSpawned;
        public bool bossSpawned;
        public bool bossDefeated;
        public bool finalWaveSpawned;
    }
}
