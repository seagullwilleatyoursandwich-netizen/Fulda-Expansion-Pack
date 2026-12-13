using GHPC;
using GHPC.AI.Platoons;
using GHPC.Mission.Data;
using System;
using System.Collections.Generic;

namespace Fulda1989.FailRate
{
    // These comments are mostly for when i forget or for other modders to read
    // Per-platoon formation index and size for FRS guarantee slots (first N members keep hop-0 originals).
    internal static class FailRatePlatoonState
    {
        // GHPC spawns platoon members in formation order; index 0 is platoon leader.
        static readonly Dictionary<int, int> PlatoonSpawnCounters = new Dictionary<int, int>();

        // Set while DynamicMissionComposer spawns platoon members (PlatoonData on the spawn transform).
        internal static int? ActivePlatoonInstanceId;

        // True only inside SpawnUnitAtTransform prefix/postfix.
        internal static bool InsideComposerSpawnScope;

        internal static bool CurrentSpawnIsPlatoonLeaderSlot = true;

        // unitKeys.Length from DynamicMissionComposer.SpawnPlatoon (must set before member spawns).
        static int PendingPlatoonSpawnSize;

        // GHPC can stack multiple PlatoonData on one spawn-point transform; Unity instance IDs are not one-per-platoon.
        static int NextPlatoonSpawnId;
        internal static int CurrentPlatoonSpawnId;

        static readonly Dictionary<int, int> ExpectedMembersByPlatoonId = new Dictionary<int, int>();

        // True when this spawn is the only vehicle in its spawn scope (see GetKnownPlatoonMemberCount).
        internal static bool IsLoneVehicleSpawn
        {
            get
            {
                if (!ActivePlatoonInstanceId.HasValue)
                    return true;

                int size = GetKnownPlatoonMemberCount();
                if (size == 0)
                    return false;

                return size <= 1;
            }
        }

        // 0 = unknown or not in a tracked platoon; 1 = one-vehicle platoon; N = multi-vehicle platoon.
        internal static int GetKnownPlatoonMemberCount()
        {
            if (!ActivePlatoonInstanceId.HasValue)
                return 0;

            if (ExpectedMembersByPlatoonId.TryGetValue(ActivePlatoonInstanceId.Value, out int expected))
                return expected;

            if (PendingPlatoonSpawnSize > 0)
                return PendingPlatoonSpawnSize;

            return 0;
        }

        internal static int GetCurrentPlatoonMemberIndex()
        {
            if (!ActivePlatoonInstanceId.HasValue)
                return -1;

            if (!PlatoonSpawnCounters.TryGetValue(ActivePlatoonInstanceId.Value, out int index))
                return 0;

            return index;
        }

        public static void BeginPlatoonSpawn(string[] unitKeys)
        {
            PendingPlatoonSpawnSize = unitKeys != null ? unitKeys.Length : 0;
            CurrentPlatoonSpawnId = ++NextPlatoonSpawnId;
        }

        public static void RememberPlatoonSpawnSize(int platoonInstanceId)
        {
            if (PendingPlatoonSpawnSize <= 0)
                return;

            ExpectedMembersByPlatoonId[platoonInstanceId] = PendingPlatoonSpawnSize;
        }

        public static void BindPlatoonSpawn(PlatoonData platoonData, Faction allegiance)
        {
            if (platoonData == null)
            {
                ActivePlatoonInstanceId = null;
                CurrentSpawnIsPlatoonLeaderSlot = true;
                ClearScopedPlatoonBucketKey();
                return;
            }

            int platoonKey = CurrentPlatoonSpawnId > 0
                ? CurrentPlatoonSpawnId
                : ((UnityEngine.Object)platoonData).GetInstanceID();

            ActivePlatoonInstanceId = platoonKey;
            RememberPlatoonSpawnSize(platoonKey);
            SetScopedPlatoonBucketKey(allegiance, platoonKey);
        }

        // One bucket per platoon, or one per lone SpawnUnit call (I believe PIL does a similar thing when fetching T-55AD exclusivity)
        static string ScopedPlatoonBucketKey;
        static string ActiveSpawnBucketKey;
        static int SoloSpawnSerial;

        public static void EndPlatoonSpawn()
        {
            PendingPlatoonSpawnSize = 0;
            CurrentPlatoonSpawnId = 0;
        }

        public static void Reset()
        {
            PlatoonSpawnCounters.Clear();
            ExpectedMembersByPlatoonId.Clear();
            PendingPlatoonSpawnSize = 0;
            NextPlatoonSpawnId = 0;
            CurrentPlatoonSpawnId = 0;
            ActivePlatoonInstanceId = null;
            InsideComposerSpawnScope = false;
            CurrentSpawnIsPlatoonLeaderSlot = true;
            ScopedPlatoonBucketKey = null;
            ActiveSpawnBucketKey = null;
            SoloSpawnSerial = 0;
        }

        public static void SetScopedPlatoonBucketKey(Faction allegiance, int platoonInstanceId)
        {
            ScopedPlatoonBucketKey = $"plt:{platoonInstanceId}:{allegiance}";
        }

        public static void ClearScopedPlatoonBucketKey()
        {
            ScopedPlatoonBucketKey = null;
        }

        internal static string ScopedPlatoonBucketKeySnapshot => ScopedPlatoonBucketKey;

        public static void RestoreScopedPlatoonBucketKey(string key)
        {
            ScopedPlatoonBucketKey = key;
        }

        public static void BeginSpawnBucket(UnitMetaData metaData)
        {
            if (!string.IsNullOrEmpty(ScopedPlatoonBucketKey))
            {
                ActiveSpawnBucketKey = ScopedPlatoonBucketKey;
                return;
            }

            SoloSpawnSerial++;
            Faction allegiance = metaData != null ? metaData.Allegiance : Faction.Neutral;
            ActiveSpawnBucketKey = $"solo:{allegiance}:s{SoloSpawnSerial}";
        }

        public static void EndSpawnBucket()
        {
            ActiveSpawnBucketKey = null;
        }

        internal static string ActiveSpawnBucketKeyForCommit => ActiveSpawnBucketKey;

        public static void PreparePlatoonMemberSpawn(int platoonInstanceId)
        {
            if (!PlatoonSpawnCounters.TryGetValue(platoonInstanceId, out int index))
                index = 0;

            CurrentSpawnIsPlatoonLeaderSlot = index == 0;
        }

        public static void CommitPlatoonMemberSpawn(int platoonInstanceId, string spawnBucketKey)
        {
            if (!PlatoonSpawnCounters.TryGetValue(platoonInstanceId, out int index))
                index = 0;

            PlatoonSpawnCounters[platoonInstanceId] = index + 1;
        }

        public static bool TryConsumeGuaranteedOriginal(string anchorUniqueName, UnitMetaData metaData, int guaranteedPerPlatoon)
        {
            if (guaranteedPerPlatoon <= 0)
                return false;

            if (!ActivePlatoonInstanceId.HasValue)
                return false;

            int size = GetKnownPlatoonMemberCount();
            if (size == 1)
                return false;

            int memberIndex = GetCurrentPlatoonMemberIndex();
            if (memberIndex < 0)
                return false;

            return memberIndex < guaranteedPerPlatoon;
        }

        static string BuildSpawnBucketKey(UnitMetaData metaData)
        {
            if (!string.IsNullOrEmpty(ActiveSpawnBucketKey))
                return ActiveSpawnBucketKey;

            if (metaData == null)
                return "unknown";

            if (!string.IsNullOrEmpty(ScopedPlatoonBucketKey))
                return ScopedPlatoonBucketKey;

            if (InsideComposerSpawnScope && ActivePlatoonInstanceId.HasValue)
                return $"plt:{ActivePlatoonInstanceId.Value}:{metaData.Allegiance}";

            if (metaData.InstanceId > 0)
                return $"solo:{metaData.Allegiance}:id{metaData.InstanceId}";

            SoloSpawnSerial++;
            return $"solo:{metaData.Allegiance}:s{SoloSpawnSerial}";
        }
    }
}