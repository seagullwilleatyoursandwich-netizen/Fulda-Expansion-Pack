using GHPC;
using GHPC.Equipment.Optics;
using GHPC.Utility;
using GHPC.Vehicle;
using GHPC.Weapons;
using MelonLoader;
using ModUtil;
using Reticle;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VanillaAssetUtil.AssetUtil;

namespace Fulda1989
{
    public class PactLrfSight : Module
    {
        internal static GameObject range_readout;

        static ReticleSO reticleSO;
        static ReticleMesh.CachedReticle reticle_cached;

        public static bool Ready => range_readout != null && reticleSO != null;

        public override void UnloadDynamicAssets()
        {
            if (range_readout != null)
                Object.DestroyImmediate(range_readout);
            if (reticleSO != null)
                Object.DestroyImmediate(reticleSO);
            range_readout = null;
            reticleSO = null;
        }
        public override void LoadDynamicAssets()
        {
            if (!MissionUsesPactLrf())
                return;

            LoadT55DayReticleCacheIfNeeded();

            Vehicle t72m1 = AssetUtilApi.LoadVanillaVehicle("T72M1", temp: true);
            if (t72m1 == null)
            {
                MelonLogger.Error("[PactLrfSight] Could not load T-72M1 donor for LRF reticle cache.");
                return;
            }

            Transform gpsReticle = t72m1.transform.Find("---MAIN GUN SCRIPTS---/2A46/TPD-K1 gunner's sight/GPS/Reticle Mesh");
            if (gpsReticle == null)
            {
                MelonLogger.Error("[PactLrfSight] T-72M1 donor missing GPS Reticle Mesh path.");
                return;
            }

            gpsReticle.GetComponent<ReticleMesh>()?.Load();

            if (SharedAssets.m1ip_range_canvas == null || SharedAssets.sov_7_segment_font == null)
            {
                MelonLogger.Warning("[PactLrfSight] Range readout skipped — SharedAssets M1IP canvas or Soviet 7-segment font not loaded yet.");
            }
            else
            {
                range_readout = Object.Instantiate(SharedAssets.m1ip_range_canvas);
                if (range_readout.transform.childCount > 2)
                    Object.DestroyImmediate(range_readout.transform.GetChild(2).gameObject);
                if (range_readout.transform.childCount > 0)
                    Object.DestroyImmediate(range_readout.transform.GetChild(0).gameObject);

                range_readout.AddComponent<Reparent>();
                range_readout.SetActive(false);
                range_readout.hideFlags = HideFlags.HideAndDontSave;
                range_readout.name = "t55 range canvas";

                TextMeshProUGUI readout = range_readout.GetComponentInChildren<TextMeshProUGUI>();
                readout.font = SharedAssets.sov_7_segment_font;
                readout.fontSize = 25f;
                readout.fontSizeMax = 72f;
                readout.fontSizeMin = 18f;
                ((Graphic)readout).color = new Color(255f, 255f, 255f);
                readout.faceColor = new Color32(255, 11, 14, 255);
                readout.outlineColor = new Color32(0, 0, 0, 255);
                readout.SetText("0000");
            }

            LRFReticle();
        }

        static bool MissionUsesPactLrf() => T55AMV.PatchEnabled || T62MV.PatchEnabled;
        static void LoadT55DayReticleCacheIfNeeded()
        {
            if (ReticleMesh.cachedReticles.ContainsKey("T55"))
                return;

            Vehicle t55a = AssetUtilApi.LoadVanillaVehicle("T55A", temp: true);
            if (t55a == null)
            {
                MelonLogger.Error("[PactLrfSight] Could not load T-55A donor for day reticle cache.");
                return;
            }

            t55a.transform.Find("Gun Scripts/Sights (and FCS)/NVS/Reticle Mesh").GetComponent<ReticleMesh>().Load();
            t55a.WeaponsManager.Weapons[0].FCS.AuthoritativeOptic.reticleMesh.Load();
        }

        static void LRFReticle()
        {
            if (!ReticleMesh.cachedReticles.ContainsKey("T55") || !ReticleMesh.cachedReticles.ContainsKey("T72"))
            {
                MelonLogger.Error("[PactLrfSight] LRFReticle skipped — missing T55 or T72 reticle cache after donor load.");
                return;
            }

            reticleSO = Object.Instantiate(ReticleMesh.cachedReticles["T55"].tree);
            reticleSO.name = "T55withdalaser";

            Util.ShallowCopy(reticle_cached, ReticleMesh.cachedReticles["T55"]);
            reticle_cached.tree = reticleSO;
            reticle_cached.tree.lights = new List<ReticleTree.Light>
            {
                new ReticleTree.Light(),
            };
            reticle_cached.tree.lights[0] = ReticleMesh.cachedReticles["T55"].tree.lights[0];

            List<ReticleTree.TransformElement> elements = reticleSO.planes[0].elements;

            ReticleTree.Angular lasePoint = new ReticleTree.Angular(Vector2.zero, null, ReticleTree.GroupBase.Alignment.LasePoint);
            reticle_cached.mesh = null;
            lasePoint.name = "LasePoint";
            lasePoint.position = new ReticleTree.Position(0f, 0f, AngularLength.AngularUnit.MIL_USSR, LinearLength.LinearUnit.M);

            for (int i = 0; i <= 1; i++)
            {
                ReticleTree.Line cross = new ReticleTree.Line(Vector2.zero, 0f, 2.5f, 0.15f, 1f, null);
                cross.length = new AngularLength(2.5f, AngularLength.AngularUnit.MIL_USSR);
                cross.thickness = new AngularLength(0.15f, AngularLength.AngularUnit.MIL_USSR);
                cross.visualType = ReticleTree.VisualElement.Type.Painted;
                cross.illumination = ReticleTree.Light.Type.NightIllumination;
                cross.rotation = new AngularLength(90f * i, AngularLength.AngularUnit.DEG);
                lasePoint.elements.Add(cross);
            }

            elements.Add(lasePoint);

            ReticleTree.TransformElement t72Root = ReticleMesh.cachedReticles["T72"].tree.planes[0].elements[0];
            ReticleTree.Angular t72Scale = t72Root as ReticleTree.Angular;
            elements.Add(t72Scale);

            for (int idx = 7; idx >= 0; idx--)
            {
                if (idx < 5)
                {
                    ReticleTree.TransformElement trimGroup = elements[1];
                    if (trimGroup is ReticleTree.Angular trimAngular)
                        trimAngular.elements.RemoveAt(idx);
                }
            }

            elements.RemoveAt(0);
        }

        public static void ApplyToT55(Vehicle vic, GameObject lrfPrefab, Transform mountedMantletMisc = null)
        {
            Transform spawnRoot = vic.transform.Find("T55A_base (1)");
            Transform gun = vic.transform.Find("T55A_skeleton/HULL/Turret/GUN");
            Apply(vic, lrfPrefab, spawnRoot, gun, mountedMantletMisc);
        }

        public static void ApplyToT62(Vehicle vic, GameObject lrfPrefab, Transform mountedMantletMisc = null)
        {
            Transform spawnRoot = vic.transform.Find("T62_base/hull");
            Transform gun = vic.transform.Find("---T62_rig---/HULL/TURRET/GUN");
            Apply(vic, lrfPrefab, spawnRoot, gun, mountedMantletMisc);
        }

        static void Apply(Vehicle vic, GameObject lrfPrefab, Transform spawnRoot, Transform gun, Transform mountedMantletMisc = null)
        {
            if (gun == null)
                return;

            FireControlSystem componentInChildren = vic.GetComponentInChildren<FireControlSystem>();
            WeaponSystem weapon = vic.GetComponent<WeaponsManager>()?.Weapons?[0].Weapon;
            if (componentInChildren == null || weapon == null)
                return;

            UsableOptic dayOptic = Util.GetDayOptic(componentInChildren);
            if (dayOptic?.reticleMesh == null)
                return;

            Transform armour = null;

            if (lrfPrefab != null && spawnRoot != null)
            {
                GameObject val = Object.Instantiate(lrfPrefab, spawnRoot);
                Transform val2 = val.transform.Find("LRF");
                Transform val3 = gun;
                val.transform.SetParent(val3.GetComponent<LateFollowTarget>()._lateFollowers[0].transform);
                if (val2 != null)
                    armour = val2.Find("ARMOUR");
            }
            else if (mountedMantletMisc != null)
            {
                Transform val2 = mountedMantletMisc.Find("LRF");
                if (val2 != null)
                    armour = val2.Find("ARMOUR");
            }

            if (armour != null)
            {
                GHPC.Equipment.DestructibleComponent val5 = armour.gameObject.AddComponent<GHPC.Equipment.DestructibleComponent>();
                val5._health = 5f;
                val5._fullHealth = 5f;
                val5._pressureTolerance = 1f;
                val5._name = "laser rangefinder";
                componentInChildren.LaserComponent = val5;
                val5.Destroyed += componentInChildren.LaserDestroyed;
                componentInChildren.MaxLaserRange = 4000f;
            }
            else
            {
                string mount = mountedMantletMisc != null ? mountedMantletMisc.name : "null";
                MelonLogger.Error($"[PactLrfSight] LRF has no ARMOUR collider under mantlet mount '{mount}' (expected child LRF/ARMOUR).");
            }

            if (reticleSO != null)
            {
                dayOptic.reticleMesh.reticleSO = reticleSO;
                dayOptic.reticleMesh.reticle = reticle_cached;
                dayOptic.reticleMesh.SMR = null;
                dayOptic.reticleMesh.Load();

                dayOptic.slot.VibrationBlurScale = 0.1f;
                dayOptic.slot.VibrationShakeMultiplier = 0.2f;
            }
            else
            {
                MelonLogger.Error("[PactLrfSight] Gunsight reticle not applied — LRF reticle assets missing (T55/T72 cache or reticleSO).");
            }

            if (range_readout == null)
                return;

            weapon.FCS.gameObject.AddComponent<LimitedLRF>();

            GameObject val6 = Object.Instantiate(range_readout);
            val6.GetComponent<Reparent>().NewParent = dayOptic.transform;
            val6.transform.GetChild(0).localPosition = new Vector3(-284.1897f, -5.5217f, 0.1f);
            val6.SetActive(true);
            weapon.FCS.GetComponent<LimitedLRF>().canvas = val6.transform;
        }
    }
}