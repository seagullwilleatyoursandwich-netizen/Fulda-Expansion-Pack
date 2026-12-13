using GHPC;
using GHPC.Equipment;
using GHPC.State;
using GHPC.Utility;
using GHPC.Vehicle;
using GHPC.Weaponry;
using GHPC.Weapons;
using MelonLoader;
using ModUtil;
using NWH.VehiclePhysics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using VanillaAssetUtil.AssetUtil;
using Module = ModUtil.Module;

// note for modders: this is a new structure style for my vehicles! this way i can just comment out each portion of the vehicle's build process which should make future debugging ALOT easier
// if you look thru the leopard 2k for instance you can see the ENTIRE thing is handled through convert() which is perfectly fine normally but not for a vic with 2k lines :yikes:

namespace Fulda1989
{
    public class T62MV : Module
    {
        static MelonPreferences_Entry<bool> t62mv_patch;

        const string StockSmokeLauncherObjectName = "T72M Gills -Smoke Launcher System";
        const int SmokeTubeCount = 8;

        static VehicleSmokeManager.SmokeSlot[] launcherDonorSlotBlueprints;
        static bool launcherDonorLoaded;
        static bool launcherDonorHasSmokeLauncher;
        static GameObject launcherDonorSmokePrefab;
        static bool launcherDonorSmokeGrenadeRequiresCrewBrain;
        static VehicleSmokeManager.CrewBrainFlag launcherDonorSmokeGrenadeRequiredCrewPositions;
        static float launcherDonorLaunchAngle;
        static Vector2 launcherDonorDistanceRange;
        static VehicleSmokeManager.ProjectileCalculationType launcherDonorCalculationType;
        static string launcherDonorShootSmokeEvent;
        static VehicleSmokeBehavioursScriptable launcherDonorVehicleSmokeBehaviours;

        static readonly FieldInfo VehicleSmokeManagerBrokerField = typeof(UnitInfoBroker).GetField("_vehicleSmokeManager", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        static string smokeLogTag = "[T62MV]";
        static string smokeSpawnRootName = "T62MV_SmokeSpawnRoot";
        static string smokeForwardTurretPath = "---T62_rig---/HULL/TURRET";
        static string smokeForwardGunPath = "---T62_rig---/HULL/TURRET/GUN";

        public static bool PatchEnabled => t62mv_patch != null && t62mv_patch.Value;

        public struct MvVariant
        {
            public string FriendlyName;
            public bool ImprovedEngine;
            public bool UsesBm36;
        }

        public static bool TryGetVariant(string uniqueName, out MvVariant variant)
        {
            variant = default;

            if (string.IsNullOrEmpty(uniqueName))
                return false;

            if (string.Equals(uniqueName, FuldaStandaloneRegistrations.T62MvUnit, StringComparison.OrdinalIgnoreCase))
            {
                variant = new MvVariant { FriendlyName = "T-62MV", ImprovedEngine = false, UsesBm36 = false };
                return true;
            }

            if (string.Equals(uniqueName, FuldaStandaloneRegistrations.T62Mv1Unit, StringComparison.OrdinalIgnoreCase))
            {
                variant = new MvVariant { FriendlyName = "T-62MV-1", ImprovedEngine = true, UsesBm36 = true };
                return true;
            }

            return false;
        }

        public static void Config(MelonPreferences_Category cfg)
        {
            t62mv_patch = cfg.CreateEntry<bool>("T-62MV Patch", true);
            t62mv_patch.Comment = "Standalone T-62MV and T-62MV-1, found in the customiser.";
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

                if (!TryGetVariant(vic.UniqueName, out MvVariant variant))
                    continue;

                vic_go.AddComponent<AlreadyConverted>();
                vic._friendlyName = variant.FriendlyName;

                ApplyLoadout(vic, variant.UsesBm36);
                ApplyEngine(vic_go, variant.ImprovedEngine);

                GameObject k1_full = GameObject.Instantiate(PactModernisation_Assets.t62mv_full);
                PactModernisation_Assets.ApplyT80bSkirtMaterial(k1_full);

                Transform hull = vic.transform.Find("---T62_rig---/HULL");
                Transform turret = vic.transform.Find("---T62_rig---/HULL/TURRET");
                Transform mantlet = vic.transform.Find("---T62_rig---/HULL/TURRET/GUN");

                Transform era_hull = k1_full.transform.Find("HULL K1");
                Transform era_turret = k1_full.transform.Find("TURRET K1");
                Transform era_mantlet = k1_full.transform.Find("MANTLET MISC");
                Transform mountedMantletMisc = null;

                if (era_hull != null)
                {
                    era_hull.SetParent(hull, false);

                    era_hull.localPosition = new Vector3(-0.135f, 0.8f, -0.67f);
                    era_hull.localEulerAngles = new Vector3(0f, 90f, 0f);
                    era_hull.localScale = new Vector3(0.12f, 0.12f, 0.12f);

                    Transform hull_late_follow = vic.transform.GetComponent<LateFollowTarget>()._lateFollowers[0].transform;
                    era_hull.SetParent(hull_late_follow, false);
                }

                if (era_turret != null)
                {
                    era_turret.SetParent(turret, false);

                    era_turret.localPosition = new Vector3(-0.125f, 1.545f, -0.44f);
                    era_turret.localEulerAngles = new Vector3(0f, 90f, 0f);
                    era_turret.localScale = new Vector3(0.12f, 0.12f, 0.12f);

                    Transform turret_late_follow = turret.GetComponent<LateFollowTarget>()._lateFollowers[0].transform;
                    era_turret.SetParent(turret_late_follow, false);
                }

                if (era_mantlet != null)
                {
                    era_mantlet.SetParent(mantlet, false);

                    era_mantlet.localPosition = new Vector3(-0.13f, 1.52f, -0.45f);
                    era_mantlet.localEulerAngles = new Vector3(0f, 90f, 0f);
                    era_mantlet.localScale = new Vector3(0.12f, 0.12f, 0.12f);

                    Transform mantlet_late_follow = mantlet.GetComponent<LateFollowTarget>()._lateFollowers[0].transform;
                    era_mantlet.SetParent(mantlet_late_follow, false);
                    mountedMantletMisc = era_mantlet;
                }
                Transform hullnet = hull.transform.Find("T62 hull net");
                GameObject.Destroy(hullnet.gameObject);
                Transform turretnet = turret.transform.Find("T62 turret net");
                GameObject.Destroy(turretnet.gameObject);
                Transform ammoboxes = turret.transform.Find("ammobox");
                GameObject.Destroy(ammoboxes.gameObject);
                Transform towhook = vic.transform.Find("T62_accessories/tow_loop");
                GameObject.Destroy(towhook.gameObject);

                Transform turret_misc = era_turret != null ? era_turret.Find("TURRET MISC") : null;
                SetupK1KitSmoke(vic, turret_misc);

                GameObject.Destroy(k1_full);

                PactLrfSight.ApplyToT62(vic, null, mountedMantletMisc);
                PactBastion.ApplyToT62(vic);
            }

            yield break;
        }

        /// <summary>
        /// Base T-62MV: leave stock AP alone (vanilla T-62 already carries 3BM28 — same as PIL).
        /// T-62MV-1 only: swap slot 0 to custom 3BM36. Bastion rack work happens later in PactBastion.
        /// </summary>
        static void ApplyLoadout(Vehicle vic, bool usesBm36)
        {
            if (!usesBm36)
                return;

            if (Ammo_115mm.clip_codex_3bm36 == null)
            {
                MelonLogger.Warning("[T62MV] 3BM36 clip missing; T-62MV-1 keeps stock 3BM28.");
                return;
            }

            LoadoutManager loadout = vic.GetComponent<LoadoutManager>();
            WeaponsManager weapons = vic.GetComponent<WeaponsManager>();
            if (loadout == null || loadout.LoadedAmmoList == null)
                return;

            loadout.LoadedAmmoList.AmmoClips[0] = Ammo_115mm.clip_codex_3bm36;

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

        const float T62Mv1MaxPower = 650f;

        static void ApplyEngine(GameObject vic_go, bool improved)
        {
            if (!improved)
                return;

            VehicleController controller = vic_go.GetComponent<VehicleController>();
            NwhChassis chassis = vic_go.GetComponent<NwhChassis>();
            if (controller?.engine == null || chassis == null)
                return;

            float stockPower = chassis._originalEnginePower;
            if (stockPower <= 0f)
                stockPower = controller.engine.maxPower;
            if (stockPower <= 0f)
                stockPower = T62Mv1MaxPower;

            float powerScale = T62Mv1MaxPower / stockPower;

            controller.engine.maxPower = T62Mv1MaxPower;
            chassis._originalEnginePower = T62Mv1MaxPower;
            chassis._maxForwardSpeed *= powerScale;
            chassis._maxReverseSpeed *= powerScale;

            if (controller.speedLimiter > 0.01f)
                controller.speedLimiter *= powerScale;
        }

        // smoke system: T-72 donor ballistic values, wired in convert() tho

        public static void SetupK1KitSmoke(
            Vehicle vic,
            Transform turretMisc,
            string spawnRootName = "T62MV_SmokeSpawnRoot",
            string forwardRefTurretPath = "---T62_rig---/HULL/TURRET",
            string forwardRefGunPath = "---T62_rig---/HULL/TURRET/GUN",
            string logTag = "[T62MV]")
        {
            smokeSpawnRootName = spawnRootName;
            smokeForwardTurretPath = forwardRefTurretPath;
            smokeForwardGunPath = forwardRefGunPath;
            smokeLogTag = logTag;

            VehicleSmokeManager smokeManager = ConfigureT62MvStockSmokeLauncher(vic);
            if (smokeManager != null && turretMisc != null)
                WireT62MvSmokeCaps(smokeManager, turretMisc);
            if (smokeManager != null)
                PatchSmokeManagerBroker(vic, smokeManager);
        }

        static VehicleSmokeManager FindLauncherDonorManager(Vehicle donor)
        {
            if (donor == null)
                return null;

            Transform gills = donor.transform.Find(StockSmokeLauncherObjectName);
            if (gills != null)
            {
                VehicleSmokeManager gillsManager = gills.GetComponent<VehicleSmokeManager>();
                if (gillsManager != null)
                    return gillsManager;
            }

            Transform t72m1Launcher = donor.transform.Find("T72M1 -Smoke Launcher System");
            if (t72m1Launcher != null)
            {
                VehicleSmokeManager t72Manager = t72m1Launcher.GetComponent<VehicleSmokeManager>();
                if (t72Manager != null)
                    return t72Manager;
            }

            return donor.GetComponentInChildren<VehicleSmokeManager>(true);
        }

        static bool TryEnsureLauncherDonorFromT72m()
        {
            if (launcherDonorLoaded)
                return launcherDonorSlotBlueprints != null && launcherDonorSlotBlueprints.Length >= SmokeTubeCount;

            Vehicle donor = AssetUtilApi.LoadVanillaVehicle("T72M1", temp: true);
            string donorLabel = "T72M1";
            if (donor == null)
            {
                donor = AssetUtilApi.LoadVanillaVehicle("T72M", temp: true);
                donorLabel = "T72M";
            }

            if (donor == null)
            {
                MelonLogger.Error($"{smokeLogTag} Could not load T-72M smoke donor (T72M / T72M1).");
                return false;
            }

            VehicleSmokeManager donorManager = FindLauncherDonorManager(donor);
            if (donorManager?._smokeSlots == null || donorManager._smokeSlots.Length < SmokeTubeCount)
            {
                MelonLogger.Error($"{smokeLogTag} {donorLabel} donor smoke manager ({donorManager?.gameObject.name ?? "missing"}) has fewer than {SmokeTubeCount} slots.");
                return false;
            }

            launcherDonorHasSmokeLauncher = donorManager._hasSmokeLauncher;
            launcherDonorSmokePrefab = donorManager._smokePrefab;
            launcherDonorSmokeGrenadeRequiresCrewBrain = donorManager._smokeGrenadeRequiresCrewBrain;
            launcherDonorSmokeGrenadeRequiredCrewPositions = donorManager._smokeGrenadeRequiredCrewPositions;
            launcherDonorLaunchAngle = donorManager._launchAngle;
            launcherDonorDistanceRange = donorManager._distanceRange;
            launcherDonorCalculationType = donorManager._calculationType;
            launcherDonorShootSmokeEvent = donorManager._shootSmokeEvent;
            launcherDonorVehicleSmokeBehaviours = donorManager._vehicleSmokeBehaviours;

            launcherDonorSlotBlueprints = new VehicleSmokeManager.SmokeSlot[donorManager._smokeSlots.Length];
            for (int i = 0; i < donorManager._smokeSlots.Length; i++)
            {
                VehicleSmokeManager.SmokeSlot source = donorManager._smokeSlots[i];
                launcherDonorSlotBlueprints[i] = new VehicleSmokeManager.SmokeSlot
                {
                    Angle = source.Angle,
                    DisableVisualOnUse = source.DisableVisualOnUse,
                    ScaleBoneToZero = source.ScaleBoneToZero,
                    Rounds = source.Rounds,
                };
            }

            launcherDonorLoaded = true;
            //MelonLogger.Msg($"[T62MV] Cached {donorLabel} launcher donor from \"{donorManager.gameObject.name}\" " + $"(slots={donorManager._smokeSlots.Length}; salvos configured locally as 4x2).");
            return true;
        }

        static VehicleSmokeManager FindStockSmokeManager(Vehicle vic)
        {
            if (vic == null)
                return null;

            Transform stockRoot = vic.transform.Find(StockSmokeLauncherObjectName);
            if (stockRoot != null)
                return stockRoot.GetComponent<VehicleSmokeManager>();

            VehicleSmokeManager[] managers = vic.GetComponentsInChildren<VehicleSmokeManager>(true);
            return managers.Length > 0 ? managers[0] : null;
        }

        static VehicleSmokeManager ConfigureT62MvStockSmokeLauncher(Vehicle vic)
        {
            if (vic == null)
                return null;

            VehicleSmokeManager stock = FindStockSmokeManager(vic);
            if (stock == null)
            {
                MelonLogger.Error($"{smokeLogTag} No stock smoke manager ({StockSmokeLauncherObjectName}).");
                return null;
            }

            if (!TryEnsureLauncherDonorFromT72m())
                return null;

            CopyLauncherSettingsFromDonor(stock, vic);
            EnsureLauncherSmokeSlots(stock);
            ApplyLauncherSalvos(stock);

            //MelonLogger.Msg($"[T62MV] Configured stock smoke manager ({stock.gameObject.name}): " + $"launcher={stock._hasSmokeLauncher}, screen={stock._hasSmokeScreen}, slots={stock._smokeSlots?.Length ?? 0}.");

            return stock;
        }

        static void CopyLauncherSettingsFromDonor(VehicleSmokeManager target, Vehicle vic)
        {
            GameObject stockRequiredActiveLauncher = target._requiredActiveLauncherObject;

            target._hasSmokeLauncher = launcherDonorHasSmokeLauncher;
            target._smokePrefab = launcherDonorSmokePrefab;
            target._smokeGrenadeRequiresCrewBrain = launcherDonorSmokeGrenadeRequiresCrewBrain;
            target._smokeGrenadeRequiredCrewPositions = launcherDonorSmokeGrenadeRequiredCrewPositions;
            target._launchAngle = launcherDonorLaunchAngle;
            target._distanceRange = launcherDonorDistanceRange;
            target._calculationType = launcherDonorCalculationType;
            target._shootSmokeEvent = launcherDonorShootSmokeEvent;
            target._vehicleSmokeBehaviours = launcherDonorVehicleSmokeBehaviours;
            target._requiredActiveLauncherObject = stockRequiredActiveLauncher;

            EnsureForwardReference(target, vic);
        }

        static void EnsureForwardReference(VehicleSmokeManager target, Vehicle vic)
        {
            Transform turret = vic.transform.Find(smokeForwardTurretPath);
            if (turret != null)
            {
                target._forwardReference = turret;
                return;
            }

            Transform gun = vic.transform.Find(smokeForwardGunPath);
            if (gun != null)
                target._forwardReference = gun;
        }

        static void EnsureLauncherSmokeSlots(VehicleSmokeManager target)
        {
            if (launcherDonorSlotBlueprints == null || launcherDonorSlotBlueprints.Length < SmokeTubeCount)
            {
                MelonLogger.Error($"{smokeLogTag} T-72M launcher slot blueprints are not available.");
                return;
            }

            Transform spawnRoot = target.transform.Find(smokeSpawnRootName);
            if (spawnRoot == null)
            {
                GameObject rootObject = new GameObject(smokeSpawnRootName);
                rootObject.transform.SetParent(target.transform, false);
                spawnRoot = rootObject.transform;
            }
            else
            {
                for (int c = spawnRoot.childCount - 1; c >= 0; c--)
                    UnityEngine.Object.Destroy(spawnRoot.GetChild(c).gameObject);
            }

            VehicleSmokeManager.SmokeSlot[] slots = new VehicleSmokeManager.SmokeSlot[SmokeTubeCount];
            for (int i = 0; i < SmokeTubeCount; i++)
            {
                VehicleSmokeManager.SmokeSlot donorSlot = launcherDonorSlotBlueprints[i];
                VehicleSmokeManager.SmokeSlot slot = new VehicleSmokeManager.SmokeSlot
                {
                    Angle = donorSlot.Angle,
                    DisableVisualOnUse = true,
                    ScaleBoneToZero = true,
                    Rounds = 1,
                };

                GameObject spawnObject = new GameObject("Smoke Spawn " + i);
                spawnObject.transform.SetParent(spawnRoot, false);
                slot.SpawnLocation = spawnObject.transform;
                slots[i] = slot;
            }

            target._smokeSlots = slots;
        }

        static void ApplyLauncherSalvos(VehicleSmokeManager stock)
        {
            ConfigureT62MvSmokeSalvos(stock);
        }

        static void PatchSmokeManagerBroker(Vehicle vic, VehicleSmokeManager manager)
        {
            if (vic?.InfoBroker == null || manager == null || VehicleSmokeManagerBrokerField == null)
                return;

            VehicleSmokeManagerBrokerField.SetValue(vic.InfoBroker, manager);
        }

        static Transform FindChildByNameRecursive(Transform root, string targetName)
        {
            if (root == null || string.IsNullOrEmpty(targetName))
                return null;

            if (string.Equals(root.name, targetName, StringComparison.Ordinal))
                return root;

            for (int i = 0; i < root.childCount; i++)
            {
                Transform match = FindChildByNameRecursive(root.GetChild(i), targetName);
                if (match != null)
                    return match;
            }

            return null;
        }

        static void WireT62MvSmokeCaps(VehicleSmokeManager smokeManager, Transform turretMisc)
        {
            if (smokeManager?._smokeSlots == null || turretMisc == null)
                return;

            Transform smokes = turretMisc.Find("SMOKES");
            if (smokes == null)
                smokes = FindChildByNameRecursive(turretMisc, "SMOKES");

            if (smokes == null)
            {
                MelonLogger.Warning($"{smokeLogTag} TURRET MISC/SMOKES not found on kit.");
                return;
            }

            int wired = 0;
            for (int i = 0; i < SmokeTubeCount && i < smokeManager._smokeSlots.Length; i++)
            {
                string capName = "SMOKE CAP " + i;
                Transform cap = smokes.Find(capName);
                if (cap == null)
                    cap = FindChildByNameRecursive(smokes, capName);

                if (cap == null)
                {
                    MelonLogger.Warning($"{smokeLogTag} Missing {capName} under SMOKES.");
                    continue;
                }

                VehicleSmokeManager.SmokeSlot slot = smokeManager._smokeSlots[i];

                if (slot.SpawnLocation == null)
                    continue;

                Renderer renderer = cap.GetComponent<Renderer>();
                if (renderer == null)
                    renderer = cap.GetComponentInChildren<Renderer>(true);

                MeshRenderer displayMesh = cap.GetComponent<MeshRenderer>();
                if (displayMesh == null)
                    displayMesh = cap.GetComponentInChildren<MeshRenderer>(true);

                slot.DisplayBone = cap;
                slot.DisableVisualOnUse = true;
                slot.ScaleBoneToZero = true;
                slot.DisplayMesh = displayMesh;

                Transform spawn = slot.SpawnLocation.transform;
                spawn.SetParent(cap, false);
                if (renderer != null)
                    spawn.position = renderer.bounds.center;
                else
                    spawn.localPosition = Vector3.zero;

                wired++;
            }

            if (wired < SmokeTubeCount)
            {
                MelonLogger.Warning($"{smokeLogTag} Wired {wired}/{SmokeTubeCount} smoke caps; missing caps spawn from hull fallback positions.");
            }
            else
            {
                //MelonLogger.Msg($"[T62MV] Wired {wired} smoke caps on stock smoke manager.");
            }
        }

        static void ConfigureT62MvSmokeSalvos(VehicleSmokeManager smokeManager)
        {
            const int salvoCount = 4;
            const int tubesPerSalvo = 2;

            if (smokeManager == null)
                return;

            if (smokeManager._smokeSlots == null || smokeManager._smokeSlots.Length < SmokeTubeCount)
            {
                MelonLogger.Warning($"{smokeLogTag} Expected {SmokeTubeCount} smoke slots; found {smokeManager._smokeSlots?.Length ?? 0}. Salvos not reconfigured.");
                return;
            }

            VehicleSmokeManager.SmokePattern[] patterns = new VehicleSmokeManager.SmokePattern[salvoCount];
            int nextSlot = 0;

            for (int salvo = 0; salvo < salvoCount; salvo++)
            {
                patterns[salvo] = new VehicleSmokeManager.SmokePattern
                {
                    SmokePatternData = new VehicleSmokeManager.SmokePatternData[tubesPerSalvo],
                };

                for (int tube = 0; tube < tubesPerSalvo; tube++)
                {
                    patterns[salvo].SmokePatternData[tube] = new VehicleSmokeManager.SmokePatternData
                    {
                        SmokeSlotIndex = nextSlot++,
                    };
                }
            }

            smokeManager._smokeGroups = patterns;
            smokeManager._currentSmokeGroupIndex = 0;

            //MelonLogger.Msg("[T62MV] Smoke salvos: 4 shots x 2 tubes (0-1, 2-3, 4-5, 6-7).");
        }

        public override void LoadStaticAssets()
        {
            if (!t62mv_patch.Value)
                return;

            if (PactModernisation_Assets.t62mv_full == null)
            {
                MelonLogger.Error("Could not find t62mv_full inside bundle, please check that your fulda1989 assets are installed!");
                return;
            }

            PactModernisation_Assets.t62mv_full.hideFlags = HideFlags.DontUnloadUnusedAsset;

            Transform hull_k1 = PactModernisation_Assets.t62mv_full.transform.Find("HULL K1/HULL K1 ERA");
            Transform turret_k1 = PactModernisation_Assets.t62mv_full.transform.Find("TURRET K1/TURRET K1 ERA");

            Kontakt1.Setup(hull_k1, hull_k1.parent);
            Kontakt1.Setup(turret_k1, turret_k1.parent);

            MelonLogger.Msg("Loaded T62MV ERA asset successfully");

            Transform skirt_armour = PactModernisation_Assets.t62mv_full.transform.Find("HULL K1/HULL MISC/SKIRTS/armour");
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
            Transform skirt_armour2 = PactModernisation_Assets.t62mv_full.transform.Find("HULL K1/HULL MISC/SKIRTS (1)/armour");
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

            Transform lrfArmour = PactModernisation_Assets.t62mv_full.transform.Find("MANTLET MISC/LRF/ARMOUR");
            if (lrfArmour != null)
            {
                lrfArmour.gameObject.tag = "Penetrable";
                lrfArmour.gameObject.layer = 8;
                UniformArmor armor = lrfArmour.gameObject.AddComponent<UniformArmor>();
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