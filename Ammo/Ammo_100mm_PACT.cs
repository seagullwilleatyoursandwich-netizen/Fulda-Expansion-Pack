using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GHPC.State;
using GHPC.Weapons;
using MelonLoader;
using UnityEngine;
using GHPC.Weaponry;
using ModUtil;
using VanillaAssetUtil.AssetUtil;

namespace Fulda1989
{
    public class Ammo_100mm_PACT : ModUtil.Module
    {
        public static Dictionary<string, AmmoClipCodexScriptable> ap;
        public static Dictionary<string, AmmoClipCodexScriptable> heat;

        public static AmmoClipCodexScriptable clip_codex_3bk17;
        public static AmmoType.AmmoClip clip_3bk17;
        public static AmmoCodexScriptable ammo_codex_3bk17;
        public static AmmoType ammo_3bk17;
        public static GameObject ammo_3bk17_vis = null;

        public static void CreateCompositeOptimizations()
        {
        }

        public static IEnumerator CreateCompositeOptimizationsDeferred(GameState _)
        {
            CreateCompositeOptimizations();
            yield break;
        }

        public override void UnloadDynamicAssets()
        {
            GameObject.DestroyImmediate(ammo_3bk17_vis);
        }

        public override void LoadDynamicAssets()
        {
            AssetUtilApi.LoadVanillaVehicle("T55A", temp: true);

            AmmoClipCodexScriptable clip_3bk5m = Resources.FindObjectsOfTypeAll<AmmoClipCodexScriptable>().FirstOrDefault(c => c != null && c.name == "clip_3BK5M");
            AmmoType template_3bk5m = Resources.FindObjectsOfTypeAll<AmmoCodexScriptable>().Where(o => o != null && o.name == "ammo_3BK5M").Select(o => o.AmmoType).FirstOrDefault();

            if (template_3bk5m == null)
            {
                MelonLogger.Error("[100MM PACT] 3BK17 not registered — 3BK5M template missing (T-55 donor).");
                return;
            }

            ammo_3bk17 = new AmmoType();
            Util.ShallowCopy(ammo_3bk17, template_3bk5m);
            ammo_3bk17.Caliber = 100f;
            ammo_3bk17.Name = "3BK17 HEAT-FS-T";
            ammo_3bk17.Mass = 10f;
            ammo_3bk17.Coeff = 0.25f;
            ammo_3bk17.MuzzleVelocity = 1085f;
            ammo_3bk17.RhaPenetration = 400f;
            ammo_3bk17.TntEquivalentKg = 0.25f;
            ammo_3bk17.AlwaysProduceBlast = true;
            ammo_3bk17.MaxSpallRha = 12;
            ammo_3bk17.MinSpallRha = 1;
            ammo_3bk17.ShatterOnRicochet = false;
            ammo_3bk17.DetonateSpallCount = 50;
            ammo_3bk17.SectionalArea = 0.0087f;
            ammo_3bk17.ForcedSpallAngle = 60;
            ammo_3bk17.IgnoreSlat = true;
            ammo_3bk17.Category = AmmoType.AmmoCategory.ShapedCharge;
            ammo_3bk17.CertainRicochetAngle = 3;
            ammo_3bk17.SpallMultiplier = 1.2f;
            ammo_3bk17.MicroFragScaling = 0.6f;

            Util.Coalesce(ref ammo_codex_3bk17);
            ammo_codex_3bk17.AmmoType = ammo_3bk17;
            ammo_codex_3bk17.name = "ammo_3bk17";

            clip_3bk17 = new AmmoType.AmmoClip();
            clip_3bk17.Capacity = 1;
            clip_3bk17.Name = "3BK17 HEAT-FS-T";
            clip_3bk17.MinimalPattern = new AmmoCodexScriptable[1];
            clip_3bk17.MinimalPattern[0] = ammo_codex_3bk17;

            Util.Coalesce(ref clip_codex_3bk17);
            clip_codex_3bk17.name = "clip_3bk17";
            clip_codex_3bk17.CompatibleWeaponSystems = clip_3bk5m?.CompatibleWeaponSystems != null ? clip_3bk5m.CompatibleWeaponSystems.ToArray() : new WeaponSystemCodexScriptable[0];
            clip_codex_3bk17.ClipType = clip_3bk17;

            if (template_3bk5m.VisualModel == null)
            {
                MelonLogger.Error("[100MM PACT] 3BK5M has no visual model for 3BK17.");
                return;
            }

            ammo_3bk17_vis = GameObject.Instantiate(template_3bk5m.VisualModel);
            ammo_3bk17_vis.name = "3bk17 visual";
            ammo_3bk17.VisualModel = ammo_3bk17_vis;
            ammo_3bk17.VisualModel.GetComponent<AmmoStoredVisual>().AmmoType = ammo_3bk17;
            ammo_3bk17.VisualModel.GetComponent<AmmoStoredVisual>().AmmoScriptable = ammo_codex_3bk17;

            Util.CacheAmmo(ammo_3bk17);

            ap = new Dictionary<string, AmmoClipCodexScriptable>()
            {
            };

            heat = new Dictionary<string, AmmoClipCodexScriptable>()
            {
                ["3BK17"] = clip_codex_3bk17,
            };
        }
    }
}