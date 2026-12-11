using System;

namespace Nocxur.Core
{
    // Deterministic seeded RNG. Port of the web build mulberry32 style generator,
    // so a run seed always reproduces the same spawns and rolls.
    public sealed class Rng
    {
        private uint state;

        public Rng(int seed)
        {
            state = (uint)seed;
            if (state == 0) state = 1;
        }

        public uint NextUInt()
        {
            unchecked
            {
                state += 0x6D2B79F5;
                uint t = state;
                t = MathU32.Multiply(t ^ (t >> 15), t | 1);
                t ^= t + MathU32.Multiply(t ^ (t >> 7), t | 61);
                return t ^ (t >> 14);
            }
        }

        public float Next()
        {
            return NextUInt() / 4294967296f;
        }

        public float Range(float min, float max)
        {
            return min + Next() * (max - min);
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive) return minInclusive;
            return minInclusive + (int)(Next() * (maxExclusive - minInclusive));
        }

        public bool Chance(float probability)
        {
            return Next() < probability;
        }

        public T Pick<T>(System.Collections.Generic.IList<T> list)
        {
            if (list == null || list.Count == 0) return default;
            int index = (int)(Next() * list.Count);
            if (index >= list.Count) index = list.Count - 1;
            return list[index];
        }
    }

    internal static class MathU32
    {
        public static uint Multiply(uint a, uint b)
        {
            unchecked { return a * b; }
        }
    }
}
