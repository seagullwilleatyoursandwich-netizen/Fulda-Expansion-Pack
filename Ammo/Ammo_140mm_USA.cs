using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GHPC.State;
using GHPC.Weapons;
using UnityEngine;
using GHPC.Weaponry;
using MelonLoader;

namespace Fulda1989
{
    public class Ammo_140mm_USA : ModUtil.Module
    {
        public static Dictionary<string, AmmoClipCodexScriptable> ap;
        public static Dictionary<string, AmmoClipCodexScriptable> heat;

        public static AmmoClipCodexScriptable clip_codex_xm964;
        public static AmmoType.AmmoClip clip_xm964;
        public static AmmoCodexScriptable ammo_codex_xm964;
        public static AmmoType ammo_xm964;

        public static AmmoClipCodexScriptable clip_codex_xm965;
        public static AmmoType.AmmoClip clip_xm965;
        public static AmmoCodexScriptable ammo_codex_xm965;
        public static AmmoType ammo_xm965;

        public static GameObject ammo_xm964_vis;
        public static GameObject ammo_xm965_vis;

        public static void CreateCompositeOptimizations()
        {
            var compositeOptimizationsXm964 = new List<AmmoType.ArmorOptimization>();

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
                optimization.RhaRatio = 0.90f;
                compositeOptimizationsXm964.Add(optimization);
            }

            ammo_xm964.ArmorOptimizations = compositeOptimizationsXm964.ToArray();
        }

        public static IEnumerator CreateCompositeOptimizationsDeferred(GameState _)
        {
            CreateCompositeOptimizations();
            yield break;
        }

        public override void UnloadDynamicAssets()
        {
            GameObject.DestroyImmediate(ammo_xm964_vis);
            GameObject.DestroyImmediate(ammo_xm965_vis);
        }

        public override void LoadDynamicAssets()
        {
            if (USA_Ammo_Assets.ammo_APFSDS == null)
            {
                MelonLogger.Error("[140MM USA] XM964 not registered — M833 template missing (load USA_Ammo_Assets first).");
                return;
            }

            if (USA_Ammo_Assets.ammo_HEAT == null)
            {
                MelonLogger.Error("[140MM USA] XM965 not registered — M456 template missing (load USA_Ammo_Assets first).");
                return;
            }

            // XM964 APFSDS-T
            ammo_xm964 = new AmmoType();
            Util.ShallowCopy(ammo_xm964, USA_Ammo_Assets.ammo_APFSDS);
            ammo_xm964.Name = "XM964 APFSDS-T";
            ammo_xm964.Caliber = 140;
            ammo_xm964.RhaPenetration = 960;
            ammo_xm964.MuzzleVelocity = 1870;
            ammo_xm964.Mass = 8.31f;
            ammo_xm964.SectionalArea = 0.0010f;
            ammo_xm964.Coeff = 0.2f;
            ammo_xm964.CachedIndex = -1;
            ammo_xm964.SpallMultiplier = 1f;
            ammo_xm964.CertainRicochetAngle = 4f;
            ammo_xm964.MaxSpallRha = 18f;
            ammo_xm964.MinSpallRha = 2f;
            ammo_xm964.ShatterOnRicochet = true;
            ammo_xm964.MaximumRange = 3800f;

            Util.Coalesce(ref ammo_codex_xm964);
            ammo_codex_xm964.AmmoType = ammo_xm964;
            ammo_codex_xm964.name = "ammo_xm964";

            clip_xm964 = new AmmoType.AmmoClip();
            clip_xm964.Capacity = 1;
            clip_xm964.Name = "XM964 APFSDS-T";
            clip_xm964.MinimalPattern = new AmmoCodexScriptable[1];
            clip_xm964.MinimalPattern[0] = ammo_codex_xm964;

            Util.Coalesce(ref clip_codex_xm964);
            clip_codex_xm964.name = "clip_xm964";
            clip_codex_xm964.CompatibleWeaponSystems = new WeaponSystemCodexScriptable[1];
            clip_codex_xm964.ClipType = clip_xm964;

            // XM965 HEAT-FS-T
            ammo_xm965 = new AmmoType();
            Util.ShallowCopy(ammo_xm965, USA_Ammo_Assets.ammo_HEAT);
            ammo_xm965.Name = "XM965 HEAT-FS-T";
            ammo_xm965.Caliber = 140;
            ammo_xm965._radius = 0.0625f;
            ammo_xm965.RhaPenetration = 700f;
            ammo_xm965.TntEquivalentKg = 4.2f;
            ammo_xm965.MuzzleVelocity = 1500f;
            ammo_xm965.Mass = 16.3f;
            ammo_xm965.MaxSpallRha = 18;
            ammo_xm965.MinSpallRha = 2;
            ammo_xm965.CertainRicochetAngle = 3f;
            ammo_xm965.ShatterOnRicochet = false;
            ammo_xm965.DetonateSpallCount = 70;
            ammo_xm965.SectionalArea = 0.0112f;
            ammo_xm965.Coeff = 0.22f;
            ammo_xm965.ForcedSpallAngle = 60;
            ammo_xm965.IgnoreSlat = true;
            ammo_xm965.CachedIndex = -1;
            ammo_xm965.AlwaysProduceBlast = true;
            ammo_xm965.Category = AmmoType.AmmoCategory.ShapedCharge;
            ammo_xm965.SpallMultiplier = 1.10f;
            ammo_xm965.MicroFragScaling = 0.8f;
            ammo_xm965.MaximumRange = 3250f;

            Util.Coalesce(ref ammo_codex_xm965);
            ammo_codex_xm965.AmmoType = ammo_xm965;
            ammo_codex_xm965.name = "ammo_xm965";

            clip_xm965 = new AmmoType.AmmoClip();
            clip_xm965.Capacity = 1;
            clip_xm965.Name = "XM965 HEAT-FS-T";
            clip_xm965.MinimalPattern = new AmmoCodexScriptable[1];
            clip_xm965.MinimalPattern[0] = ammo_codex_xm965;

            Util.Coalesce(ref clip_codex_xm965);
            clip_codex_xm965.name = "clip_xm965";
            clip_codex_xm965.CompatibleWeaponSystems = new WeaponSystemCodexScriptable[1];
            clip_codex_xm965.ClipType = clip_xm965;

            if (USA_Ammo_Assets.ammo_APFSDS.VisualModel == null)
                MelonLogger.Error("[140MM USA] XM964 has no M833 visual to copy.");
            else
            {
                ammo_xm964_vis = GameObject.Instantiate(USA_Ammo_Assets.ammo_APFSDS.VisualModel);
                ammo_xm964_vis.name = "XM964 visual";
                ammo_xm964_vis.SetActive(true);
                ammo_xm964.VisualModel = ammo_xm964_vis;
                ammo_xm964.VisualModel.GetComponent<AmmoStoredVisual>().AmmoType = ammo_xm964;
                ammo_xm964.VisualModel.GetComponent<AmmoStoredVisual>().AmmoScriptable = ammo_codex_xm964;
            }

            if (USA_Ammo_Assets.ammo_HEAT.VisualModel == null)
                MelonLogger.Error("[140MM USA] XM965 has no M456 visual to copy.");
            else
            {
                ammo_xm965_vis = GameObject.Instantiate(USA_Ammo_Assets.ammo_HEAT.VisualModel);
                ammo_xm965_vis.name = "XM965 visual";
                ammo_xm965_vis.SetActive(true);
                ammo_xm965.VisualModel = ammo_xm965_vis;
                ammo_xm965.VisualModel.GetComponent<AmmoStoredVisual>().AmmoType = ammo_xm965;
                ammo_xm965.VisualModel.GetComponent<AmmoStoredVisual>().AmmoScriptable = ammo_codex_xm965;
            }

            Util.CacheAmmo(ammo_xm964);
            Util.CacheAmmo(ammo_xm965);

            ap = new Dictionary<string, AmmoClipCodexScriptable>
            {
                ["XM964"] = clip_codex_xm964,
            };

            heat = new Dictionary<string, AmmoClipCodexScriptable>
            {
                ["XM965"] = clip_codex_xm965,
            };
        }
    }
}