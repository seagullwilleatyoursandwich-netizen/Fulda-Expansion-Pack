using GHPC;
using GHPC.Mission;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Fulda1989
{
    // Appends or removes Fulda vehicles in GHPC theater campaign rosters (TheaterMetaScriptable), the keys should match customizer unique names (same as FuldaStandaloneRegistrations)
    public static class FuldaCampaignRoster
    {
        public enum CampaignFaction
        {
            // Factions[0] on AllTheaters[0] — USA roster in the default Fulda theater.
            Usa = 0,
            Nva = 1,
            Ussr = 2,
            Gdr = 3, // not currently ingame, will go unused until it does
        }

        private sealed class Entry
        {
            public string Key;
            public string FriendlyName;
            public Func<bool> IsEnabled;
            public CampaignFaction Faction = CampaignFaction.Usa;
            public UnitType Type = UnitType.GroundVehicle;
            public UnitClass Class = UnitClass.Tank;
            public EffectivenessTier Tier;
            public float SpawnRatio = 1f;
            public int BlockUntilMissionsCompleted;
            public float Prevalence = 0.5f;
            public string LogisticsDonorKey;
        }

        private static readonly Entry[] Catalog =
        {
            new Entry
            {
                Key = FuldaStandaloneRegistrations.Leo2K,
                FriendlyName = "Leopard 2K",
                IsEnabled = () => LEO2K.PatchEnabled,
                Tier = EffectivenessTier.FirstLine,
                SpawnRatio = 1.25f,
                BlockUntilMissionsCompleted = 0,
                Prevalence = 0.9f,
                LogisticsDonorKey = "M1",
            },
            new Entry
            {
                Key = FuldaStandaloneRegistrations.Leo2A4,
                FriendlyName = "Leopard 2A4 (1988)",
                IsEnabled = () => LEO2A4.PatchEnabled,
                Tier = EffectivenessTier.FirstLine,
                SpawnRatio = 0.9f,
                BlockUntilMissionsCompleted = 1,
                Prevalence = 0.8f,
                LogisticsDonorKey = "M1IP",
            },
            new Entry
            {
                Key = FuldaStandaloneRegistrations.Leo2A4_86,
                FriendlyName = "Leopard 2A4 (1986)",
                IsEnabled = () => LEO2A4_86.PatchEnabled,
                Tier = EffectivenessTier.SecondLine,
                SpawnRatio = 1.1f,
                BlockUntilMissionsCompleted = 0,
                Prevalence = 1f,
                LogisticsDonorKey = "M1IP",
            },
            new Entry
            {
                Key = FuldaStandaloneRegistrations.Leo2A4_140,
                FriendlyName = "NPzK-140 (1991)",
                IsEnabled = () => LEO2A4_140.PatchEnabled,
                Tier = EffectivenessTier.FirstLine,
                SpawnRatio = 0.25f,
                BlockUntilMissionsCompleted = 2,
                Prevalence = 0.55f,
                LogisticsDonorKey = "M1IP",
            },
            new Entry
            {
                Key = FuldaStandaloneRegistrations.M60A1RiseEra,
                FriendlyName = "M60A1 RISE(P) 1991",
                IsEnabled = () => M60ERA.PatchEnabled,
                Tier = EffectivenessTier.SecondLine,
                SpawnRatio = 1f,
                BlockUntilMissionsCompleted = 0,
                Prevalence = 1.25f,
                LogisticsDonorKey = "M1IP",
            },
            new Entry
            {
                Key = FuldaStandaloneRegistrations.M60A3TtsEra,
                FriendlyName = "M60A3 TTS 1991",
                IsEnabled = () => M60ERA.PatchEnabled,
                Tier = EffectivenessTier.SecondLine,
                SpawnRatio = 0.8f,
                BlockUntilMissionsCompleted = 1,
                Prevalence = 1.1f,
                LogisticsDonorKey = "M1IP",
            },
            new Entry
            {
                Key = FuldaStandaloneRegistrations.M60A3Tts1994,
                FriendlyName = "M60A3 TTS (1994)",
                IsEnabled = () => M60ERA.PatchEnabled,
                Tier = EffectivenessTier.FirstLine,
                SpawnRatio = 0.7f,
                BlockUntilMissionsCompleted = 2,
                Prevalence = 0.95f,
                LogisticsDonorKey = "M1IP",
            },
            new Entry
            {
                Key = FuldaStandaloneRegistrations.T64AvUnit,
                FriendlyName = "T-64AV",
                IsEnabled = () => T64AV.PatchEnabled,
                Faction = CampaignFaction.Ussr,
                Tier = EffectivenessTier.SecondLine,
                SpawnRatio = 0.9f,
                BlockUntilMissionsCompleted = 0,
                Prevalence = 1.1f,
                LogisticsDonorKey = "T64A84",
            },
            new Entry
            {
                Key = FuldaStandaloneRegistrations.T64Bv1988Unit,
                FriendlyName = "T-64BV obr.1988",
                IsEnabled = () => T64BV.PatchEnabled,
                Faction = CampaignFaction.Ussr,
                Tier = EffectivenessTier.FirstLine,
                SpawnRatio = 0.75f,
                BlockUntilMissionsCompleted = 1,
                Prevalence = 0.95f,
                LogisticsDonorKey = "T80B",
            },
            new Entry
            {
                Key = FuldaStandaloneRegistrations.T64BvUnit,
                FriendlyName = "T-64BV obr.1985",
                IsEnabled = () => T64BV.PatchEnabled,
                Faction = CampaignFaction.Ussr,
                Tier = EffectivenessTier.FirstLine,
                SpawnRatio = 1f,
                BlockUntilMissionsCompleted = 0,
                Prevalence = 1.05f,
                LogisticsDonorKey = "T80B",
            },
            new Entry
            {
                Key = FuldaStandaloneRegistrations.T64Bv1_1988Unit,
                FriendlyName = "T-64BV1 obr.1988",
                IsEnabled = () => T64BV.PatchEnabled,
                Faction = CampaignFaction.Ussr,
                Tier = EffectivenessTier.SecondLine,
                SpawnRatio = 0.75f,
                BlockUntilMissionsCompleted = 1,
                Prevalence = 0.95f,
                LogisticsDonorKey = "T80B",
            },
            new Entry
            {
                Key = FuldaStandaloneRegistrations.T64Bv1Unit,
                FriendlyName = "T-64BV1 obr.1985",
                IsEnabled = () => T64BV.PatchEnabled,
                Faction = CampaignFaction.Ussr,
                Tier = EffectivenessTier.SecondLine,
                SpawnRatio = 1f,
                BlockUntilMissionsCompleted = 1,
                Prevalence = 1.05f,
                LogisticsDonorKey = "T80B",
            },
            new Entry
            {
                Key = FuldaStandaloneRegistrations.T55MvUnit,
                FriendlyName = "T-55AMV",
                IsEnabled = () => T55AMV.PatchEnabled,
                Faction = CampaignFaction.Ussr,
                Tier = EffectivenessTier.SecondLine,
                SpawnRatio = 1.1f,
                BlockUntilMissionsCompleted = 0,
                Prevalence = 1.3f,
                LogisticsDonorKey = "T62",
            },
            new Entry
            {
                Key = FuldaStandaloneRegistrations.T55Amv1Unit,
                FriendlyName = "T-55AMV-1",
                IsEnabled = () => T55AMV.PatchEnabled,
                Faction = CampaignFaction.Ussr,
                Tier = EffectivenessTier.SecondLine,
                SpawnRatio = 1.1f,
                BlockUntilMissionsCompleted = 0,
                Prevalence = 1.25f,
                LogisticsDonorKey = "T62",
            },
            new Entry
            {
                Key = FuldaStandaloneRegistrations.T62MvUnit,
                FriendlyName = "T-62MV",
                IsEnabled = () => T62MV.PatchEnabled,
                Faction = CampaignFaction.Ussr,
                Tier = EffectivenessTier.SecondLine,
                SpawnRatio = 1.1f,
                BlockUntilMissionsCompleted = 0,
                Prevalence = 1.2f,
                LogisticsDonorKey = "T62",
            },
            new Entry
            {
                Key = FuldaStandaloneRegistrations.T62Mv1Unit,
                FriendlyName = "T-62MV-1",
                IsEnabled = () => T62MV.PatchEnabled,
                Faction = CampaignFaction.Ussr,
                Tier = EffectivenessTier.FirstLine,
                SpawnRatio = 1.1f,
                BlockUntilMissionsCompleted = 1,
                Prevalence = 1.15f,
                LogisticsDonorKey = "T62",
            },
        };

        public static void StartApply()
        {
            MelonCoroutines.Start(ApplyRoutine());
        }

        private static IEnumerator ApplyRoutine()
        {
            TheaterMetaScriptable theaterMeta = null;

            while (theaterMeta == null)
            {
                theaterMeta = Resources.FindObjectsOfTypeAll<TheaterMetaScriptable>().FirstOrDefault();

                if (theaterMeta == null)
                    yield return null;
            }

            if (theaterMeta.AllTheaters == null || theaterMeta.AllTheaters.Length == 0)
            {
                MelonLogger.Error("[VIC CAMPAIGN] No theater data exists.");
                yield break;
            }

            var byFaction = Catalog.GroupBy(e => e.Faction);

            foreach (var group in byFaction)
            {
                TheaterFactionMetadata faction = ResolveFaction(theaterMeta, group.Key);

                if (faction == null || faction.AllUnits == null)
                {
                    MelonLogger.Error("[VIC CAMPAIGN] Faction or AllUnits is null for " + group.Key + ".");
                    continue;
                }

                ApplyToFaction(faction, group.ToArray());
            }

            yield break;
        }

        private static TheaterFactionMetadata ResolveFaction(TheaterMetaScriptable theaterMeta, CampaignFaction faction)
        {
            if (theaterMeta.AllTheaters == null || theaterMeta.AllTheaters.Length == 0)
                return null;

            TheaterMetadata theater = theaterMeta.AllTheaters[0];

            if (theater.Factions == null || theater.Factions.Length == 0)
                return null;

            int index = (int)faction;

            if (index < 0 || index >= theater.Factions.Length)
                return null;

            return theater.Factions[index];
        }

        private static void ApplyToFaction(TheaterFactionMetadata faction, Entry[] entries)
        {
            HashSet<string> managedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (Entry entry in entries)
                managedKeys.Add(entry.Key);

            List<TheaterUnitMetadata> units = faction.AllUnits.ToList();

            units.RemoveAll(meta =>
            {
                if (meta == null || string.IsNullOrEmpty(meta.Key))
                    return false;

                if (!managedKeys.Contains(meta.Key))
                    return false;

                Entry entry = FindEntry(meta.Key);
                return entry != null && !entry.IsEnabled();
            });

            foreach (Entry entry in entries)
            {
                if (!entry.IsEnabled())
                    continue;

                TheaterUnitMetadata donor = ResolveLogisticsDonor(units, entry.LogisticsDonorKey);

                TheaterUnitMetadata existing = units.FirstOrDefault(meta =>
                    meta != null && string.Equals(meta.Key, entry.Key, StringComparison.OrdinalIgnoreCase));

                if (existing != null)
                {
                    existing.Tier = entry.Tier;
                    continue;
                }

                if (donor == null)
                {
                    MelonLogger.Warning("[VIC CAMPAIGN] Skipped " + entry.Key + ": logistics donor " + entry.LogisticsDonorKey + " not in roster.");
                    continue;
                }

                units.Add(new TheaterUnitMetadata
                {
                    Key = entry.Key,
                    FriendlyName = entry.FriendlyName,
                    Type = entry.Type,
                    Class = entry.Class,
                    Tier = entry.Tier,
                    SpawnRatio = entry.SpawnRatio,
                    BlockUntilMissionsCompleted = entry.BlockUntilMissionsCompleted,
                    Prevalence = entry.Prevalence,
                    LogisticsModifierCurve = donor.LogisticsModifierCurve,
                });
            }

            faction.AllUnits = units.ToArray();
        }

        private static Entry FindEntry(string key)
        {
            return Catalog.FirstOrDefault(e => string.Equals(e.Key, key, StringComparison.OrdinalIgnoreCase));
        }

        private static TheaterUnitMetadata ResolveLogisticsDonor(List<TheaterUnitMetadata> units, string donorKey)
        {
            TheaterUnitMetadata donor = units.FirstOrDefault(meta =>
                meta != null && string.Equals(meta.Key, donorKey, StringComparison.OrdinalIgnoreCase));

            if (donor != null)
                return donor;

            return null;
        }
    }
}