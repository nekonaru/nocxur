using System;
using UnityEngine;

namespace Nocxur.Data
{
    public enum ElementId { None, Fire, Water, Earth, Wind, Lightning, Light, Steam, Lava, Solar, EmberStorm, Ice, Storm, Crystal, Tempest }
    public enum WeaponForm { Projectile, Orbit, Chain, Aura, Mine, Mortar, Boomerang }
    public enum EnemyBehavior { Chase, Zigzag, Ranged, Charger, Boss, Weave }

    [Serializable]
    public class EnemyData
    {
        public string id;
        public int hp;
        public float speed;
        public float damage;
        public int xp;
        public float radius;
        public float armor;
        public EnemyBehavior behavior;
        public float range;
        public float shootCd;
        public bool elite;
        public string nameKey;
    }

    [Serializable]
    public class WeaponData
    {
        public string id;
        public ElementId element;
        public WeaponForm form;
        public float damage;
        public float cooldown;
        public int count;
        public int pierce;
        public float area;
        public float speed;
        public float life;
        public float range;
        public int jumps;
        public float radius;
        public float orbitRadius;
        public float orbitSpeed;
        public float triggerRadius;
        public string pairedPassive;
        public string evolutionKey;
    }

    [Serializable]
    public class PassiveData
    {
        public string id;
        public float maxHp;
        public float speedMul;
        public float magnetMul;
        public float damageMul;
        public float cooldownAdd;
        public float armor;
        public float regen;
        public float areaMul;
        public float durationMul;
        public int projectileAdd;
        public float critChance;
        public float lifesteal;
        public float xpMul;
        public float critDamage;
        public float coinMul;
    }

    [Serializable]
    public class CharacterData
    {
        public string id;
        public string weaponId;
        public float maxHpMod;
        public float speedMul;
        public float dashCdMul;
        public float armor;
        public float hitInvuln;
        public float passiveAreaPer5Levels;
    }

    [Serializable]
    public class SpawnBand
    {
        public float from;
        public float to;
        public float rate;
        public string[] pool;
    }

    [Serializable]
    public class AreaData
    {
        public string id;
        public string nameKey;
        public float nightLength;
        public int chestKillEvery;
        public int finalWaveCount;
        public float scalingMul;
        public Color groundA;
        public Color groundB;
        public SpawnBand[] bands;
    }

    [Serializable]
    public class TrialData
    {
        public string id;
        public float rewardMul = 1f;
        public float enemySpeedMul = 1f;
        public float enemyHpMul = 1f;
        public float spawnMul = 1f;
        public float playerHpMul = 1f;
    }

    [Serializable]
    public class RelicData
    {
        public string id;
        public bool rune;
        public int[] gradeWeights;
    }

    [Serializable]
    public class ResearchNodeData
    {
        public string id;
        public string branch;
        public int tier;
        public string stat;
        public float perTier;
        public int cost;
    }

    // One database asset holds the whole balance set. Individual entries stay
    // plain serializable data so the editor setup script can author them in
    // code and designers can still retune numbers in the inspector.
    [CreateAssetMenu(menuName = "Nocxur/Game Database")]
    public sealed class GameDatabase : ScriptableObject
    {
        public EnemyData[] enemies;
        public WeaponData[] weapons;
        public PassiveData[] passives;
        public CharacterData[] characters;
        public AreaData[] areas;
        public TrialData[] trials;
        public RelicData[] relics;
        public ResearchNodeData[] researchNodes;

        public EnemyData Enemy(string id)
        {
            if (enemies == null) return null;
            foreach (var e in enemies) if (e.id == id) return e;
            return null;
        }

        public WeaponData Weapon(string id)
        {
            if (weapons == null) return null;
            foreach (var w in weapons) if (w.id == id) return w;
            return null;
        }

        public CharacterData Character(string id)
        {
            if (characters == null) return null;
            foreach (var c in characters) if (c.id == id) return c;
            return null;
        }

        public AreaData Area(string id)
        {
            if (areas == null) return null;
            foreach (var a in areas) if (a.id == id) return a;
            return null;
        }

        public TrialData Trial(string id)
        {
            if (trials == null) return null;
            foreach (var t in trials) if (t.id == id) return t;
            return trials.Length > 0 ? trials[0] : new TrialData { id = "none" };
        }

        public SpawnBand BandFor(AreaData area, float t)
        {
            if (area == null || area.bands == null || area.bands.Length == 0) return null;
            foreach (var band in area.bands)
            {
                if (t >= band.from && t < band.to) return band;
            }
            return area.bands[area.bands.Length - 1];
        }
    }

    public static class ElementNames
    {
        public static string StatusFor(ElementId element)
        {
            switch (element)
            {
                case ElementId.Fire: return "burn";
                case ElementId.Water: return "wet";
                case ElementId.Earth: return "hindered";
                case ElementId.Wind: return "knocked";
                case ElementId.Lightning: return "shocked";
                case ElementId.Light: return "dazzled";
                case ElementId.Ice: return "frozen";
                case ElementId.Lava: return "burn";
                case ElementId.Steam: return "confused";
                case ElementId.Solar: return "burn";
                case ElementId.EmberStorm: return "burn";
                case ElementId.Storm: return "shocked";
                case ElementId.Crystal: return "hindered";
                case ElementId.Tempest: return "knocked";
                default: return null;
            }
        }

        public static string FusionKey(ElementId a, ElementId b)
        {
            string ka = a.ToString().ToLowerInvariant();
            string kb = b.ToString().ToLowerInvariant();
            return string.CompareOrdinal(ka, kb) <= 0 ? ka + "|" + kb : kb + "|" + ka;
        }
    }
}
