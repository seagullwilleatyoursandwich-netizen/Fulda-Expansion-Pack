using GHPC;
using GHPC.Equipment.Optics;
using GHPC.Utility;
using GHPC.Vehicle;
using GHPC.Weaponry;
using GHPC.Weapons;
using MelonLoader;
using ModUtil;
using System.Linq;
using UnityEngine;
using VanillaAssetUtil.AssetUtil;

namespace Fulda1989
{
    public class PactBastion : Module
    {
        public static AmmoClipCodexScriptable clip_codex_9m117;

        static AmmoType.AmmoClip clip_9m117;
        static AmmoCodexScriptable ammo_codex_9m117;
        static AmmoType ammo_9m117;
        static GameObject ammo_9m117_vis;

        public static bool Ready => clip_codex_9m117 != null;

        public override void UnloadDynamicAssets()
        {
            if (ammo_9m117_vis != null)
                Object.DestroyImmediate(ammo_9m117_vis);
            ammo_9m117_vis = null;
            clip_codex_9m117 = null;
        }

        public override void LoadDynamicAssets()
        {
            if (!T55AMV.PatchEnabled && !T62MV.PatchEnabled)
                return;

            if (clip_codex_9m117 != null)
                return;

            AmmoType heVisualDonor = SharedAssets.ammo_3of412;
            if (heVisualDonor == null)
            {
                AssetUtilApi.LoadVanillaVehicle("T80B", temp: true);
                AmmoCodexScriptable of412 = Resources.FindObjectsOfTypeAll<AmmoCodexScriptable>()
                    .FirstOrDefault(o => o != null && o.name == "ammo_3OF412");
                if (of412 != null)
                    heVisualDonor = of412.AmmoType;
            }

            if (heVisualDonor == null || heVisualDonor.VisualModel == null)
            {
                MelonLogger.Error("[PactBastion] ammo_3OF412 missing; cannot build 9M117 visual (load SharedAssets / T80B first).");
                return;
            }

            AssetUtilApi.LoadVanillaVehicle("STATIC_9K111_SA", temp: true);
            AmmoCodexScriptable[] codices = Resources.FindObjectsOfTypeAll<AmmoCodexScriptable>();
            AmmoType ammo_9m111 = codices.Where(o => o != null && o.name == "ammo_9M111").Select(o => o.AmmoType).FirstOrDefault();
            if (ammo_9m111 == null)
            {
                MelonLogger.Error("[PactBastion] Could not resolve ammo_9M111 donor for 9M117 Bastion.");
                return;
            }

            ammo_9m117 = new AmmoType();
            Util.ShallowCopy(ammo_9m117, ammo_9m111);
            ammo_9m117.Name = "9M117 Bastion";
            ammo_9m117.Mass = 18.8f;
            ammo_9m117.Coeff = 0.25f;
            ammo_9m117.Caliber = 100f;
            ammo_9m117.MuzzleVelocity = 350f;
            ammo_9m117.RhaPenetration = 550f;
            ammo_9m117.TntEquivalentKg = 4.77f;
            ammo_9m117.TurnSpeed = 0.25f;
            ammo_9m117.RangedFuseTime = 12.5f;
            ammo_9m117.SpiralPower = 25f;
            ammo_9m117.SpiralAngularRate = 1800f;
            ammo_9m117.ArmingDistance = 45f;
            ammo_9m117.ShortName = AmmoType.AmmoShortName.Missile;

            Util.Coalesce(ref ammo_codex_9m117);
            ammo_codex_9m117.AmmoType = ammo_9m117;
            ammo_codex_9m117.name = "ammo_9m117";

            clip_9m117 = new AmmoType.AmmoClip();
            clip_9m117.Capacity = 1;
            clip_9m117.Name = "9M117 Bastion";
            clip_9m117.MinimalPattern = new AmmoCodexScriptable[1];
            clip_9m117.MinimalPattern[0] = ammo_codex_9m117;

            Util.Coalesce(ref clip_codex_9m117);
            clip_codex_9m117.name = "clip_9m117";
            clip_codex_9m117.ClipType = clip_9m117;

            ammo_9m117_vis = Object.Instantiate(heVisualDonor.VisualModel);
            ammo_9m117_vis.name = "9M117 visual";
            ammo_9m117.VisualModel = ammo_9m117_vis;
            ammo_9m117.VisualModel.GetComponent<AmmoStoredVisual>().AmmoType = ammo_9m117;
            ammo_9m117.VisualModel.GetComponent<AmmoStoredVisual>().AmmoScriptable = ammo_codex_9m117;

            Util.CacheAmmo(ammo_9m117);
        }

        public static void ApplyToT55(Vehicle vic)
        {
            Transform turret = vic.transform.Find("T55A_skeleton/HULL/Turret");
            Apply(vic, turret, "T55A_skeleton/HULL/Turret", new[] { 16, 18, 6, 3 });
        }

        public static void ApplyToT62(Vehicle vic)
        {
            Transform turret = vic.transform.Find("---T62_rig---/HULL/TURRET");
            Apply(vic, turret, "---T62_rig---/HULL/TURRET", new[] { 20, 10, 6, 4 });
        }

        static void Apply(Vehicle vic, Transform turret, string guidanceParentPath, int[] totalAmmoCounts)
        {
            if (!Ready || turret == null)
            {
                if (!Ready)
                    MelonLogger.Warning($"[PactBastion] 9M117 not ready; skipping Bastion on {vic?.FriendlyName}.");
                return;
            }

            LoadoutManager loadout = vic.GetComponent<LoadoutManager>();
            WeaponsManager weaponsManager = vic.GetComponent<WeaponsManager>();
            if (loadout?.LoadedAmmoList == null || weaponsManager?.Weapons == null || weaponsManager.Weapons.Length == 0)
                return;

            WeaponSystem weapon = weaponsManager.Weapons[0].Weapon;
            FireControlSystem fcs = vic.GetComponentInChildren<FireControlSystem>();
            if (weapon?.Feed == null || fcs == null)
                return;

            UsableOptic dayOptic = Util.GetDayOptic(fcs);
            if (dayOptic == null)
                return;

            HideNightSightCover(turret);

            weapon.Feed.ReloadDuringMissileTracking = false;

            GameObject guidanceGo = new GameObject("guidance computer");
            guidanceGo.transform.SetParent(vic.transform, false);
            guidanceGo.AddComponent<MissileGuidanceUnit>();
            Reparent reparent = guidanceGo.AddComponent<Reparent>();
            reparent.NewParent = vic.transform.Find(guidanceParentPath);
            reparent.Awake();

            MissileGuidanceUnit guidance = guidanceGo.GetComponent<MissileGuidanceUnit>();
            guidance.AimElement = weapon.FCS.AimTransform;
            weapon.GuidanceUnit = guidance;
            weapon.Feed._missileGuidance = guidance;

            Transform laserCanvas = fcs.GetComponent<LimitedLRF>()?.canvas;
            BOM.Add(dayOptic.transform, laserCanvas);

            if (!loadout.LoadedAmmoList.AmmoClips.Any(c => c != null && string.Equals(c.name, "clip_9m117", System.StringComparison.OrdinalIgnoreCase)))
                loadout.LoadedAmmoList.AmmoClips = Util.AppendToArray(loadout.LoadedAmmoList.AmmoClips, clip_codex_9m117);

            loadout._totalAmmoTypes = 4;
            loadout.TotalAmmoCounts = totalAmmoCounts;

            LoadoutManager.RackLoadoutFixedChoice[] bastionRack = new LoadoutManager.RackLoadoutFixedChoice[]
            {
                new LoadoutManager.RackLoadoutFixedChoice { AmmoClipIndex = 3, RackSlotIndex = 0 },
                new LoadoutManager.RackLoadoutFixedChoice { AmmoClipIndex = 3, RackSlotIndex = 1 },
            };

            for (int i = 0; i < loadout.RackLoadouts.Length; i++)
            {
                if (i == 0 || i == 3)
                    loadout.RackLoadouts[i].FixedChoices = bastionRack;

                Util.EmptyRack(loadout.RackLoadouts[i].Rack);
            }

            loadout.SpawnCurrentLoadout(true);
            weapon.Feed.AmmoTypeInBreech = null;
            weapon.Feed.Start();
            loadout.RegisterAllBallistics();
        }

        static void HideNightSightCover(Transform turret)
        {
            if (turret == null)
                return;

            Transform cover = turret.Find("Night sight cover");
            if (cover != null)
            {
                cover.localScale = Vector3.zero;
                return;
            }

            foreach (Transform child in turret)
            {
                if (child != null && string.Equals(child.name, "night sight cover", System.StringComparison.OrdinalIgnoreCase))
                    child.gameObject.SetActive(false);
            }
        }
    }
}