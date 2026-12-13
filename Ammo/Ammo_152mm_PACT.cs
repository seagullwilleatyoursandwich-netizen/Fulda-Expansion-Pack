using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GHPC.State;
using GHPC.Weaponry;
using GHPC.Weapons;
using MelonLoader;
using ModUtil;
using UnityEngine;

namespace Fulda1989
{
    public class Ammo_152mm_PACT : Module
    {
        public static Dictionary<string, AmmoClipCodexScriptable> ap;
        public static Dictionary<string, AmmoClipCodexScriptable> heat;

        public static AmmoClipCodexScriptable clip_codex_zaraysk_1;
        public static AmmoType.AmmoClip clip_zaraysk_1;
        public static AmmoCodexScriptable ammo_codex_zaraysk_1;
        public static AmmoType ammo_zaraysk_1;
        public static GameObject ammo_zaraysk_1_vis;

        public static AmmoClipCodexScriptable clip_codex_zaraysk_3;
        public static AmmoType.AmmoClip clip_zaraysk_3;
        public static AmmoCodexScriptable ammo_codex_zaraysk_3;
        public static AmmoType ammo_zaraysk_3;
        public static GameObject ammo_zaraysk_3_vis;

        public static AmmoClipCodexScriptable clip_codex_zaraysk_2;
        public static AmmoType.AmmoClip clip_zaraysk_2;
        public static AmmoCodexScriptable ammo_codex_zaraysk_2;
        public static AmmoType ammo_zaraysk_2;
        public static GameObject ammo_zaraysk_2_vis;

        public static void CreateCompositeOptimizations()
        {
            if (ammo_zaraysk_3 == null)
                return;

            var compositeOptimizations = new List<AmmoType.ArmorOptimization>();

            string[] composite_names = new string[]
            {
                "5-layer upper glacis array",
                "C-Tech composite",
                "Vorschlaghammer composite",
                "Eber composite",
                "Abrams special armor gen 1 hull front",
                "Abrams special armor gen 1 mantlet",
                "Abrams special armor gen 1 turret cheeks",
                "Abrams special armor gen 1 turret sides",
                "Abrams special armor gen 0 turret cheeks",
                "Corundum ball armor",
                "Kvartz"
            };

            ArmorCodexScriptable[] armours = Resources.FindObjectsOfTypeAll<ArmorCodexScriptable>();

            foreach (string name in composite_names)
            {
                IEnumerable<ArmorCodexScriptable> possible_armours = armours.Where(o => o.name == name);
                if (possible_armours.Count() == 0)
                    continue;

                ArmorCodexScriptable armour = possible_armours.First();
                AmmoType.ArmorOptimization optimization = new AmmoType.ArmorOptimization();
                optimization.Armor = armour;
                optimization.RhaRatio = 0.80f;
                compositeOptimizations.Add(optimization);
            }

            ammo_zaraysk_3.ArmorOptimizations = compositeOptimizations.ToArray();
        }

        public static IEnumerator CreateCompositeOptimizationsDeferred(GameState _)
        {
            CreateCompositeOptimizations();
            yield break;
        }

        public override void UnloadDynamicAssets()
        {
            if (ammo_zaraysk_1_vis != null)
                Object.DestroyImmediate(ammo_zaraysk_1_vis);
            if (ammo_zaraysk_2_vis != null)
                Object.DestroyImmediate(ammo_zaraysk_2_vis);
            if (ammo_zaraysk_3_vis != null)
                Object.DestroyImmediate(ammo_zaraysk_3_vis);
        }

        public override void LoadDynamicAssets()
        {
            if (SharedAssets.ammo_3bm32 == null)
            {
                MelonLogger.Error("[152mm PACT] Zaraysk-1 not registered — 3BM32 template missing (load SharedAssets first).");
                return;
            }

            if (SharedAssets.ammo_3of26 == null)
            {
                MelonLogger.Error("[152mm PACT] Zaraysk-2 not registered — 3OF26 template missing (load SharedAssets first).");
                return;
            }

            // Zaraysk-1 APFSDS-T
            ammo_zaraysk_1 = new AmmoType();
            Util.ShallowCopy(ammo_zaraysk_1, SharedAssets.ammo_3bm32);
            ammo_zaraysk_1.Name = "Zaraysk-1 APFSDS-T";
            ammo_zaraysk_1.Caliber = 152;
            ammo_zaraysk_1.RhaPenetration = 730;
            ammo_zaraysk_1.MuzzleVelocity = 1980;
            ammo_zaraysk_1.Mass = 7.79f;
            ammo_zaraysk_1.SectionalArea = 0.0014f;
            ammo_zaraysk_1.Coeff = 0.27f;
            ammo_zaraysk_1.CachedIndex = -1;
            ammo_zaraysk_1.SpallMultiplier = 1f;
            ammo_zaraysk_1.CertainRicochetAngle = 6f;
            ammo_zaraysk_1.MaxSpallRha = 18f;
            ammo_zaraysk_1.MinSpallRha = 2f;
            ammo_zaraysk_1.ShatterOnRicochet = true;
            ammo_zaraysk_1.MaximumRange = 4000f;

            Util.Coalesce(ref ammo_codex_zaraysk_1);
            ammo_codex_zaraysk_1.AmmoType = ammo_zaraysk_1;
            ammo_codex_zaraysk_1.name = "ammo_zaraysk_1";

            clip_zaraysk_1 = new AmmoType.AmmoClip();
            clip_zaraysk_1.Capacity = 1;
            clip_zaraysk_1.Name = "Zaraysk-1 APFSDS-T";
            clip_zaraysk_1.MinimalPattern = new AmmoCodexScriptable[1];
            clip_zaraysk_1.MinimalPattern[0] = ammo_codex_zaraysk_1;

            Util.Coalesce(ref clip_codex_zaraysk_1);
            clip_codex_zaraysk_1.name = "clip_zaraysk_1";
            clip_codex_zaraysk_1.CompatibleWeaponSystems = new WeaponSystemCodexScriptable[1];
            clip_codex_zaraysk_1.ClipType = clip_zaraysk_1;

            // Zaraysk-2 HE
            ammo_zaraysk_2 = new AmmoType();
            Util.ShallowCopy(ammo_zaraysk_2, SharedAssets.ammo_3of26);
            ammo_zaraysk_2.Name = "Zaraysk-2 HE";
            ammo_zaraysk_2.Caliber = 140;
            ammo_zaraysk_2._radius = 0.0625f;
            ammo_zaraysk_2.RhaPenetration = 26f;
            ammo_zaraysk_2.TntEquivalentKg = 8.62f;
            ammo_zaraysk_2.MuzzleVelocity = 920f;
            ammo_zaraysk_2.Mass = 16.3f;
            ammo_zaraysk_2.MaxSpallRha = 18;
            ammo_zaraysk_2.MinSpallRha = 2;
            ammo_zaraysk_2.CertainRicochetAngle = 3f;
            ammo_zaraysk_2.ShatterOnRicochet = false;
            ammo_zaraysk_2.DetonateSpallCount = 70;
            ammo_zaraysk_2.SectionalArea = 0.0112f;
            ammo_zaraysk_2.Coeff = 0.35f;
            ammo_zaraysk_2.IgnoreSlat = false;
            ammo_zaraysk_2.CachedIndex = -1;
            ammo_zaraysk_2.AlwaysProduceBlast = true;
            ammo_zaraysk_2.Category = AmmoType.AmmoCategory.Explosive;
            ammo_zaraysk_2.SpallMultiplier = 1.10f;
            ammo_zaraysk_2.MicroFragScaling = 0.8f;
            ammo_zaraysk_2.MaximumRange = 2500f;

            Util.Coalesce(ref ammo_codex_zaraysk_2);
            ammo_codex_zaraysk_2.AmmoType = ammo_zaraysk_2;
            ammo_codex_zaraysk_2.name = "ammo_zaraysk_2";

            clip_zaraysk_2 = new AmmoType.AmmoClip();
            clip_zaraysk_2.Capacity = 1;
            clip_zaraysk_2.Name = "Zaraysk-2 HE";
            clip_zaraysk_2.MinimalPattern = new AmmoCodexScriptable[1];
            clip_zaraysk_2.MinimalPattern[0] = ammo_codex_zaraysk_2;

            Util.Coalesce(ref clip_codex_zaraysk_2);
            clip_codex_zaraysk_2.name = "clip_zaraysk_2";
            clip_codex_zaraysk_2.CompatibleWeaponSystems = new WeaponSystemCodexScriptable[1];
            clip_codex_zaraysk_2.ClipType = clip_zaraysk_2;

            // Zaraysk-3 APFSDS-T
            ammo_zaraysk_3 = new AmmoType();
            Util.ShallowCopy(ammo_zaraysk_3, SharedAssets.ammo_3bm32);
            ammo_zaraysk_3.Name = "Zaraysk-3 APFSDS-T";
            ammo_zaraysk_3.Caliber = 152;
            ammo_zaraysk_3.RhaPenetration = 942;
            ammo_zaraysk_3.MuzzleVelocity = 1980;
            ammo_zaraysk_3.Mass = 7.79f;
            ammo_zaraysk_3.SectionalArea = 0.0014f;
            ammo_zaraysk_3.Coeff = 0.245f;
            ammo_zaraysk_3.CachedIndex = -1;
            ammo_zaraysk_3.SpallMultiplier = 1f;
            ammo_zaraysk_3.CertainRicochetAngle = 6f;
            ammo_zaraysk_3.MaxSpallRha = 18f;
            ammo_zaraysk_3.MinSpallRha = 2f;
            ammo_zaraysk_3.ShatterOnRicochet = true;
            ammo_zaraysk_3.MaximumRange = 4000f;

            Util.Coalesce(ref ammo_codex_zaraysk_3);
            ammo_codex_zaraysk_3.AmmoType = ammo_zaraysk_3;
            ammo_codex_zaraysk_3.name = "ammo_zaraysk_3";

            clip_zaraysk_3 = new AmmoType.AmmoClip();
            clip_zaraysk_3.Capacity = 1;
            clip_zaraysk_3.Name = "Zaraysk-3 APFSDS-T";
            clip_zaraysk_3.MinimalPattern = new AmmoCodexScriptable[1];
            clip_zaraysk_3.MinimalPattern[0] = ammo_codex_zaraysk_3;

            Util.Coalesce(ref clip_codex_zaraysk_3);
            clip_codex_zaraysk_3.name = "clip_zaraysk_3";
            clip_codex_zaraysk_3.CompatibleWeaponSystems = new WeaponSystemCodexScriptable[1];
            clip_codex_zaraysk_3.ClipType = clip_zaraysk_3;

            if (SharedAssets.ammo_3bm32.VisualModel == null)
                MelonLogger.Error("[152mm PACT] Zaraysk-1 has no 3BM32 visual to copy.");
            else
            {
                ammo_zaraysk_1_vis = Object.Instantiate(SharedAssets.ammo_3bm32.VisualModel);
                ammo_zaraysk_1_vis.name = "zaraysk_1 visual";
                ammo_zaraysk_1_vis.SetActive(true);
                ammo_zaraysk_1.VisualModel = ammo_zaraysk_1_vis;
                ammo_zaraysk_1.VisualModel.GetComponent<AmmoStoredVisual>().AmmoType = ammo_zaraysk_1;
                ammo_zaraysk_1.VisualModel.GetComponent<AmmoStoredVisual>().AmmoScriptable = ammo_codex_zaraysk_1;
            }

            if (ammo_zaraysk_3 != null && SharedAssets.ammo_3bm32.VisualModel != null)
            {
                ammo_zaraysk_3_vis = Object.Instantiate(SharedAssets.ammo_3bm32.VisualModel);
                ammo_zaraysk_3_vis.name = "zaraysk_3 visual";
                ammo_zaraysk_3_vis.SetActive(true);
                ammo_zaraysk_3.VisualModel = ammo_zaraysk_3_vis;
                ammo_zaraysk_3.VisualModel.GetComponent<AmmoStoredVisual>().AmmoType = ammo_zaraysk_3;
                ammo_zaraysk_3.VisualModel.GetComponent<AmmoStoredVisual>().AmmoScriptable = ammo_codex_zaraysk_3;
            }
            else if (ammo_zaraysk_3 != null)
                MelonLogger.Error("[152mm PACT] Zaraysk-3 has no 3BM32 visual to copy.");

            if (SharedAssets.ammo_3of26.VisualModel == null)
                MelonLogger.Error("[152mm PACT] Zaraysk-2 has no 3OF26 visual to copy.");
            else
            {
                ammo_zaraysk_2_vis = Object.Instantiate(SharedAssets.ammo_3of26.VisualModel);
                ammo_zaraysk_2_vis.name = "zaraysk_2 visual";
                ammo_zaraysk_2_vis.SetActive(true);
                ammo_zaraysk_2.VisualModel = ammo_zaraysk_2_vis;
                ammo_zaraysk_2.VisualModel.GetComponent<AmmoStoredVisual>().AmmoType = ammo_zaraysk_2;
                ammo_zaraysk_2.VisualModel.GetComponent<AmmoStoredVisual>().AmmoScriptable = ammo_codex_zaraysk_2;
            }

            Util.CacheAmmo(ammo_zaraysk_1);
            Util.CacheAmmo(ammo_zaraysk_2);
            Util.CacheAmmo(ammo_zaraysk_3);

            ap = new Dictionary<string, AmmoClipCodexScriptable>
            {
                ["Zaraysk-1"] = clip_codex_zaraysk_1,
                ["Zaraysk-3"] = clip_codex_zaraysk_3,
            };

            heat = new Dictionary<string, AmmoClipCodexScriptable>
            {
                ["Zaraysk-2"] = clip_codex_zaraysk_2,
            };
        }
    }
}