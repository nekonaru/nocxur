using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;
using Nocxur.Data;

namespace Nocxur.EditorTools
{
    // Imports balance CSV files from Assets/_Game/DataCsv into the database
    // asset. Spreadsheet-first tuning: numbers live in CSV, code stays clean.
    public static class CsvImporter
    {
        private const string Folder = "Assets/_Game/DataCsv";

        public static void ImportAll(GameDatabase db)
        {
            ImportEnemies(db);
            ImportWeapons(db);
            ImportPassives(db);
            EditorUtility.SetDirty(db);
        }

        private static string[] ReadRows(string fileName, out Dictionary<string, int> header)
        {
            header = new Dictionary<string, int>();
            string path = Path.Combine(Folder, fileName);
            if (!File.Exists(path)) return Array.Empty<string>();
            string[] lines = File.ReadAllLines(path);
            if (lines.Length == 0) return Array.Empty<string>();
            string[] cols = lines[0].Split(',');
            for (int i = 0; i < cols.Length; i++) header[cols[i].Trim()] = i;
            var rows = new List<string>();
            for (int i = 1; i < lines.Length; i++)
                if (!string.IsNullOrWhiteSpace(lines[i])) rows.Add(lines[i]);
            return rows.ToArray();
        }

        private static string Col(string[] parts, Dictionary<string, int> header, string key)
        {
            return header.TryGetValue(key, out int idx) && idx < parts.Length ? parts[idx].Trim() : "";
        }

        private static float F(string[] parts, Dictionary<string, int> h, string key, float fallback = 0f)
        {
            string v = Col(parts, h, key);
            return float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed) ? parsed : fallback;
        }

        private static int I(string[] parts, Dictionary<string, int> h, string key, int fallback = 0)
        {
            string v = Col(parts, h, key);
            return int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) ? parsed : fallback;
        }

        private static bool B(string[] parts, Dictionary<string, int> h, string key)
        {
            return string.Equals(Col(parts, h, key), "true", StringComparison.OrdinalIgnoreCase);
        }

        private static void ImportEnemies(GameDatabase db)
        {
            string[] rows = ReadRows("enemies.csv", out var h);
            if (rows.Length == 0) return;
            var list = db.enemies != null ? new List<EnemyData>(db.enemies) : new List<EnemyData>();
            foreach (string row in rows)
            {
                string[] parts = row.Split(',');
                string id = Col(parts, h, "id");
                var entry = list.Find(e => e.id == id) ?? new EnemyData { id = id };
                entry.hp = I(parts, h, "hp", entry.hp);
                entry.speed = F(parts, h, "speed", entry.speed);
                entry.damage = F(parts, h, "damage", entry.damage);
                entry.xp = I(parts, h, "xp", entry.xp);
                entry.radius = F(parts, h, "radius", entry.radius);
                entry.armor = F(parts, h, "armor", entry.armor);
                string behavior = Col(parts, h, "behavior");
                if (Enum.TryParse(behavior, true, out EnemyBehavior parsed)) entry.behavior = parsed;
                entry.range = F(parts, h, "range", entry.range);
                entry.shootCd = F(parts, h, "shootCd", entry.shootCd);
                entry.elite = B(parts, h, "elite");
                entry.nameKey = Col(parts, h, "nameKey");
                if (!list.Exists(e => e.id == id)) list.Add(entry);
            }
            db.enemies = list.ToArray();
        }

        private static void ImportWeapons(GameDatabase db)
        {
            string[] rows = ReadRows("weapons.csv", out var h);
            if (rows.Length == 0) return;
            var list = db.weapons != null ? new List<WeaponData>(db.weapons) : new List<WeaponData>();
            foreach (string row in rows)
            {
                string[] parts = row.Split(',');
                string id = Col(parts, h, "id");
                var entry = list.Find(w => w.id == id) ?? new WeaponData { id = id };
                if (Enum.TryParse(Col(parts, h, "element"), true, out ElementId el)) entry.element = el;
                if (Enum.TryParse(Col(parts, h, "form"), true, out WeaponForm form)) entry.form = form;
                entry.damage = F(parts, h, "damage", entry.damage);
                entry.cooldown = F(parts, h, "cooldown", entry.cooldown);
                entry.count = I(parts, h, "count", entry.count);
                entry.pierce = I(parts, h, "pierce", entry.pierce);
                entry.area = F(parts, h, "area", entry.area);
                entry.speed = F(parts, h, "speed", entry.speed);
                entry.life = F(parts, h, "life", entry.life);
                entry.range = F(parts, h, "range", entry.range);
                entry.jumps = I(parts, h, "jumps", entry.jumps);
                entry.radius = F(parts, h, "radius", entry.radius);
                entry.orbitRadius = F(parts, h, "orbitRadius", entry.orbitRadius);
                entry.orbitSpeed = F(parts, h, "orbitSpeed", entry.orbitSpeed);
                entry.triggerRadius = F(parts, h, "triggerRadius", entry.triggerRadius);
                entry.pairedPassive = Col(parts, h, "pairedPassive");
                entry.evolutionKey = Col(parts, h, "evolutionKey");
                if (!list.Exists(w => w.id == id)) list.Add(entry);
            }
            db.weapons = list.ToArray();
        }

        private static void ImportPassives(GameDatabase db)
        {
            string[] rows = ReadRows("passives.csv", out var h);
            if (rows.Length == 0) return;
            var list = db.passives != null ? new List<PassiveData>(db.passives) : new List<PassiveData>();
            foreach (string row in rows)
            {
                string[] parts = row.Split(',');
                string id = Col(parts, h, "id");
                var entry = list.Find(p => p.id == id) ?? new PassiveData { id = id };
                entry.maxHp = F(parts, h, "maxHp", entry.maxHp);
                entry.speedMul = F(parts, h, "speedMul", entry.speedMul);
                entry.magnetMul = F(parts, h, "magnetMul", entry.magnetMul);
                entry.damageMul = F(parts, h, "damageMul", entry.damageMul);
                entry.cooldownAdd = F(parts, h, "cooldownAdd", entry.cooldownAdd);
                entry.armor = F(parts, h, "armor", entry.armor);
                entry.regen = F(parts, h, "regen", entry.regen);
                entry.areaMul = F(parts, h, "areaMul", entry.areaMul);
                entry.durationMul = F(parts, h, "durationMul", entry.durationMul);
                entry.projectileAdd = I(parts, h, "projectileAdd", entry.projectileAdd);
                entry.critChance = F(parts, h, "critChance", entry.critChance);
                entry.lifesteal = F(parts, h, "lifesteal", entry.lifesteal);
                entry.xpMul = F(parts, h, "xpMul", entry.xpMul);
                entry.critDamage = F(parts, h, "critDamage", entry.critDamage);
                entry.coinMul = F(parts, h, "coinMul", entry.coinMul);
                if (!list.Exists(p => p.id == id)) list.Add(entry);
            }
            db.passives = list.ToArray();
        }
    }
}
