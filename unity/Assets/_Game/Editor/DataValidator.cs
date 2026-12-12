using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Nocxur.Data;
using Nocxur.UI;

namespace Nocxur.EditorTools
{
    // Balance validator: catches broken references and holes before a build.
    // Setup fails loudly when validation reports errors, mirroring the design
    // rule that a build must not ship invalid data.
    public static class DataValidator
    {
        public static List<string> Validate(GameDatabase db)
        {
            var errors = new List<string>();
            if (db == null) { errors.Add("database is null"); return errors; }

            var passiveIds = new HashSet<string>();
            if (db.passives != null) foreach (var p in db.passives) passiveIds.Add(p.id);
            var weaponIds = new HashSet<string>();
            if (db.weapons != null) foreach (var w in db.weapons) weaponIds.Add(w.id);
            var enemyIds = new HashSet<string>();
            if (db.enemies != null) foreach (var e in db.enemies) enemyIds.Add(e.id);

            if (db.weapons != null)
            {
                foreach (var w in db.weapons)
                {
                    if (!passiveIds.Contains(w.pairedPassive))
                        errors.Add($"weapon {w.id} paired passive '{w.pairedPassive}' does not exist");
                    if (string.IsNullOrEmpty(w.evolutionKey) || Localization.T(w.evolutionKey) == w.evolutionKey)
                        errors.Add($"weapon {w.id} evolution key '{w.evolutionKey}' has no localization entry");
                    if (Localization.T("w_" + w.id) == "w_" + w.id)
                        errors.Add($"weapon {w.id} has no name localization entry");
                }
            }
            if (db.characters != null)
            {
                foreach (var c in db.characters)
                    if (!weaponIds.Contains(c.weaponId))
                        errors.Add($"character {c.id} starting weapon '{c.weaponId}' does not exist");
            }
            if (db.areas != null)
            {
                foreach (var area in db.areas)
                {
                    if (area.bands == null || area.bands.Length == 0)
                    {
                        errors.Add($"area {area.id} has no spawn bands");
                        continue;
                    }
                    float cursor = 0f;
                    foreach (var band in area.bands)
                    {
                        if (Mathf.Abs(band.from - cursor) > 0.01f)
                            errors.Add($"area {area.id} band gap at {cursor} (band starts {band.from})");
                        cursor = band.to;
                        foreach (string enemyId in band.pool)
                            if (!enemyIds.Contains(enemyId))
                                errors.Add($"area {area.id} spawns missing enemy '{enemyId}'");
                    }
                    if (Mathf.Abs(cursor - area.nightLength) > 0.01f)
                        errors.Add($"area {area.id} bands end at {cursor}, night length is {area.nightLength}");
                    if (area.finalWaveCount <= 0)
                        errors.Add($"area {area.id} final wave count must be positive");
                }
            }
            if (db.researchNodes != null)
            {
                var byBranch = new Dictionary<string, List<ResearchNodeData>>();
                foreach (var node in db.researchNodes)
                {
                    if (!byBranch.TryGetValue(node.branch, out var list)) { list = new List<ResearchNodeData>(); byBranch[node.branch] = list; }
                    list.Add(node);
                }
                foreach (var kv in byBranch)
                {
                    var tiers = kv.Value;
                    tiers.Sort((a, b) => a.tier.CompareTo(b.tier));
                    for (int i = 0; i < tiers.Count; i++)
                    {
                        if (tiers[i].tier != i + 1)
                            errors.Add($"research branch {kv.Key} tier sequence broken at index {i}");
                        if (i > 0 && tiers[i].cost <= tiers[i - 1].cost)
                            errors.Add($"research branch {kv.Key} costs must increase with tier");
                    }
                }
            }
            if (db.relics != null)
            {
                foreach (var r in db.relics)
                {
                    if (r.gradeWeights == null || r.gradeWeights.Length != 4)
                        errors.Add($"relic {r.id} grade weights must have 4 entries");
                }
            }
            return errors;
        }

        [MenuItem("Nocxur/Validate Balance Data")]
        public static void ValidateFromMenu()
        {
            var db = AssetDatabase.LoadAssetAtPath<GameDatabase>("Assets/_Game/Resources/GameDatabase.asset");
            if (db == null) db = BalanceFactory.CreateDatabase();
            var errors = Validate(db);
            if (errors.Count == 0)
            {
                Debug.Log("Nocxur balance validation passed.");
            }
            else
            {
                foreach (string error in errors) Debug.LogError("Balance: " + error);
                throw new InvalidOperationException($"Balance validation failed with {errors.Count} error(s).");
            }
        }
    }
}
