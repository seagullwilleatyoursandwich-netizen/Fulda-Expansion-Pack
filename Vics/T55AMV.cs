using GHPC;
using GHPC.Equipment;
using GHPC.State;
using GHPC.Utility;
using GHPC.Vehicle;
using GHPC.Weapons;
using MelonLoader;
using ModUtil;
using NWH.VehiclePhysics;
using System;
using System.Collections;
using UnityEngine;
using Module = ModUtil.Module;

namespace Fulda1989
{
    public class T55AMV : Module
    {
        static MelonPreferences_Entry<bool> t55amv_patch;

        public static bool PatchEnabled => t55amv_patch != null && t55amv_patch.Value;

        public struct AmvVariant
        {
            public string FriendlyName;
            public bool ImprovedEngine;
        }

        public static bool TryGetVariant(string uniqueName, out AmvVariant variant)
        {
            variant = default;

            if (string.IsNullOrEmpty(uniqueName))
                return false;

            if (string.Equals(uniqueName, FuldaStandaloneRegistrations.T55MvUnit, StringComparison.OrdinalIgnoreCase))
            {
                variant = new AmvVariant { FriendlyName = "T-55AMV", ImprovedEngine = false };
                return true;
            }

            if (string.Equals(uniqueName, FuldaStandaloneRegistrations.T55Amv1Unit, StringComparison.OrdinalIgnoreCase))
            {
                variant = new AmvVariant { FriendlyName = "T-55AMV-1", ImprovedEngine = true };
                return true;
            }

            return false;
        }

        public static void Config(MelonPreferences_Category cfg)
        {
            t55amv_patch = cfg.CreateEntry<bool>("T-55AMV Patch", true);
            t55amv_patch.Comment = "Enables the T-55AMV and T-55AMV-1, Standalone - found in the customiser.";
        }

        public static IEnumerator Convert(GameState _)
        {
            if (!PatchEnabled)
                yield break;

            foreach (Vehicle vic in Mod.vics)
            {
                if (vic == null)
                    continue;

                GameObject vic_go = vic.gameObject;
                if (vic_go.GetComponent<AlreadyConverted>() != null)
                    continue;

                if (!TryGetVariant(vic.UniqueName, out AmvVariant variant))
                    continue;

                vic_go.AddComponent<AlreadyConverted>();
                vic._friendlyName = variant.FriendlyName;

                ArmyBinocularLookupFix.EnsureSovietEntries(variant.FriendlyName);
                SovietManualLoaderCrewVoice.Apply(vic);

                ApplyLoadout(vic, variant);
                ApplyEngine(vic_go, variant.ImprovedEngine);

                GameObject k1_full = GameObject.Instantiate(PactModernisation_Assets.t55amv_full);
                PactModernisation_Assets.ApplyT80bSkirtMaterial(k1_full);

                Transform hull = vic.transform.Find("T55A_skeleton/HULL");
                Transform turret = vic.transform.Find("T55A_skeleton/HULL/Turret");
                Transform mantlet = vic.transform.Find("T55A_skeleton/HULL/Turret/GUN");

                Transform era_hull = k1_full.transform.Find("HULL K1");
                Transform era_turret = k1_full.transform.Find("TURRET K1");
                Transform era_mantlet = k1_full.transform.Find("MANTLET K1");
                Transform mountedMantletMisc = null;

                if (era_hull != null)
                {
                    era_hull.SetParent(hull, false);

                    era_hull.localPosition = new Vector3(-0.1f, 0.78f, -0.55f);
                    era_hull.localEulerAngles = new Vector3(0f, 90f, 0f);
                    era_hull.localScale = new Vector3(0.12f, 0.12f, 0.12f);

                    Transform hull_late_follow = vic.transform.GetComponent<LateFollowTarget>()._lateFollowers[0].transform;
                    era_hull.SetParent(hull_late_follow, false);
                }

                if (era_turret != null)
                {
                    era_turret.SetParent(turret, false);

                    era_turret.localPosition = new Vector3(-0.075f, 1.545f, -0.35f);
                    era_turret.localEulerAngles = new Vector3(0f, 90f, 0f);
                    era_turret.localScale = new Vector3(0.12f, 0.12f, 0.12f);

                    Transform turret_late_follow = turret.GetComponent<LateFollowTarget>()._lateFollowers[0].transform;
                    era_turret.SetParent(turret_late_follow, false);
                }

                if (era_mantlet != null)
                {
                    era_mantlet.SetParent(mantlet, false);

                    era_mantlet.localPosition = new Vector3(-0.09f, 1.5f, -0.5f);
                    era_mantlet.localEulerAngles = new Vector3(0f, 90f, 0f);
                    era_mantlet.localScale = new Vector3(0.12f, 0.12f, 0.12f);

                    Transform mantlet_late_follow = mantlet.GetComponent<LateFollowTarget>()._lateFollowers[0].transform;
                    era_mantlet.SetParent(mantlet_late_follow, false);
                    mountedMantletMisc = era_mantlet.Find("MANTLET MISC");
                }

                Transform turret_misc = era_turret != null ? era_turret.Find("TURRET MISC") : null;
                T62MV.SetupK1KitSmoke(vic,turret_misc,spawnRootName: "T55AMV_SmokeSpawnRoot",forwardRefTurretPath: "T55A_skeleton/HULL/Turret",forwardRefGunPath: "T55A_skeleton/HULL/Turret/GUN",logTag: "[T55AMV]");
                Transform rondels = turret.transform.Find("T55A_markings/rondels");
                GameObject.Destroy(rondels.gameObject);

                GameObject.Destroy(k1_full);

                PactLrfSight.ApplyToT55(vic, null, mountedMantletMisc);
                PactBastion.ApplyToT55(vic);
            }

            yield break;
        }

        static void ApplyLoadout(Vehicle vic, AmvVariant variant)
        {
            if (Ammo_115mm.clip_codex_3bm25 == null)
                return;

            LoadoutManager loadout = vic.GetComponent<LoadoutManager>();
            WeaponsManager weapons = vic.GetComponent<WeaponsManager>();
            if (loadout == null || loadout.LoadedAmmoList == null)
                return;

            loadout.LoadedAmmoList.AmmoClips[0] = Ammo_115mm.clip_codex_3bm25;

            if (variant.ImprovedEngine && Ammo_100mm_PACT.clip_codex_3bk17 != null)
                loadout.LoadedAmmoList.AmmoClips[1] = Ammo_100mm_PACT.clip_codex_3bk17;

            for (int i = 0; i < loadout.RackLoadouts.Length; i++)
                Util.EmptyRack(loadout.RackLoadouts[i].Rack);

            loadout.SpawnCurrentLoadout(true);

            if (weapons != null && weapons.Weapons.Length > 0)
            {
                WeaponSystem weapon = weapons.Weapons[0].Weapon;
                if (weapon?.Feed != null)
                {
                    weapon.Feed.AmmoTypeInBreech = null;
                    weapon.Feed.Start();
                }
            }

            loadout.RegisterAllBallistics();
        }

        static void ApplyEngine(GameObject vic_go, bool improved)
        {
            if (!improved)
                return;

            VehicleController controller = vic_go.GetComponent<VehicleController>();
            if (controller?.engine == null)
                return;

            controller.engine.power += 100f;
            controller.engine.maxRPM += 150f;
        }

        public override void LoadStaticAssets()
        {
            if (!t55amv_patch.Value)
                return;

            if (PactModernisation_Assets.t55amv_full == null)
            {
                MelonLogger.Error("Could not find t55amv_full inside bundle, please check that your fulda1989 assets are installed!");
                return;
            }

            PactModernisation_Assets.t55amv_full.hideFlags = HideFlags.DontUnloadUnusedAsset;

            Transform hull_k1 = PactModernisation_Assets.t55amv_full.transform.Find("HULL K1/HULL K1 ERA");
            Transform turret_k1 = PactModernisation_Assets.t55amv_full.transform.Find("TURRET K1/TURRET K1 ERA");
            Transform mantlet_k1 = PactModernisation_Assets.t55amv_full.transform.Find("MANTLET K1/MANTLET K1 ERA");

            Kontakt1.Setup(hull_k1, hull_k1.parent);
            Kontakt1.Setup(turret_k1, turret_k1.parent);
            Kontakt1.Setup(mantlet_k1, mantlet_k1.parent);

            MelonLogger.Msg("Loaded T55AMV ERA asset successfully");

            Transform skirt_armour = PactModernisation_Assets.t55amv_full.transform.Find("HULL K1/HULL MISC/SKIRTS/armour");
            foreach (MeshCollider collider in skirt_armour.GetComponentsInChildren<MeshCollider>(true))
            {
                UniformArmor armor = collider.gameObject.AddComponent<UniformArmor>();

                armor.tag = "Penetrable";
                armor.gameObject.layer = 8;
                armor._canShatterLongRods = true;
                armor._normalizesHits = true;
                armor.AngleMatters = true;
                armor._name = "lower side rubber skirt";
                armor.PrimaryHeatRha = 5f;
                armor.PrimarySabotRha = 5f;
            }
            Transform skirt_armour2 = PactModernisation_Assets.t55amv_full.transform.Find("HULL K1/HULL MISC/SKIRTS (1)/armour");
            foreach (MeshCollider collider in skirt_armour2.GetComponentsInChildren<MeshCollider>(true))
            {
                UniformArmor armor = collider.gameObject.AddComponent<UniformArmor>();

                armor.tag = "Penetrable";
                armor.gameObject.layer = 8;
                armor._canShatterLongRods = true;
                armor._normalizesHits = true;
                armor.AngleMatters = true;
                armor._name = "upper side rubber skirt";
                armor.PrimaryHeatRha = 5f;
                armor.PrimarySabotRha = 5f;
            }

            Transform lrf = PactModernisation_Assets.t55amv_full.transform.Find("MANTLET K1/MANTLET MISC/LRF/ARMOUR");
            if (lrf != null)
            {
                lrf.gameObject.tag = "Penetrable";
                lrf.gameObject.layer = 8;
                UniformArmor armor = lrf.gameObject.AddComponent<UniformArmor>();
                armor.SetName("laser rangefinder box");
                armor.PrimaryHeatRha = 15f;
                armor.PrimarySabotRha = 15f;
            }
        }

        public static void Init()
        {
            if (!PatchEnabled)
                return;

            StateController.RunOrDefer(GameState.PlayerReady, new GameStateEventHandler(Convert), GameStatePriority.Medium);
        }
    }
}