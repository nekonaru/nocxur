using System;
using System.Collections.Generic;

namespace Nocxur.Core
{
    // Single home for the safe-limit table from design section 18.10.
    // Every stat in the game resolves through here, never ad hoc.
    public static class StatRules
    {
        public static readonly Dictionary<string, Vector2Like> Limits = new Dictionary<string, Vector2Like>
        {
            { "cooldownMul", new Vector2Like(0.4f, 2.5f) },
            { "projectileCount", new Vector2Like(1f, 12f) },
            { "pierce", new Vector2Like(0f, 10f) },
            { "areaMul", new Vector2Like(0.5f, 2.5f) },
            { "lifesteal", new Vector2Like(0f, 0.05f) },
            { "critChance", new Vector2Like(0f, 0.6f) },
            { "summons", new Vector2Like(0f, 6f) },
            { "chainJumps", new Vector2Like(1f, 8f) },
            { "armor", new Vector2Like(0f, 15f) },
        };

        public static float Resolve(string statId, float baseValue, float add, float mul)
        {
            float value = (baseValue + add) * mul;
            if (!Limits.TryGetValue(statId, out var lim)) return value;
            return Math.Min(lim.y, Math.Max(lim.x, value));
        }

        public static int XpForLevel(int level)
        {
            return (int)Math.Floor(5 + 4 * level + 0.35f * level * level);
        }

        public static float DamageAfterArmor(float rawDamage, float armor)
        {
            return Math.Max(1f, rawDamage - armor);
        }
    }

    public struct Vector2Like
    {
        public float x;
        public float y;
        public Vector2Like(float x, float y) { this.x = x; this.y = y; }
    }
}
