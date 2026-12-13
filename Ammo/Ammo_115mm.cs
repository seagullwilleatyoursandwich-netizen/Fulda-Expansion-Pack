using GHPC.State;
using GHPC.Weaponry;
using GHPC.Weapons;
using MelonLoader;
using ModUtil;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VanillaAssetUtil.AssetUtil;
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
    public class Ammo_115mm : Module
    {
        /// <summary>100 mm AP for T-55AMV (clone of vanilla 3BM20). Not for T-62.</summary>
        public static AmmoClipCodexScriptable clip_codex_3bm25;
        public static AmmoType.AmmoClip clip_3bm25;
        public static AmmoCodexScriptable ammo_codex_3bm25;
        public static AmmoType ammo_3bm25;
        public static GameObject ammo_3bm25_vis;

        public static AmmoClipCodexScriptable clip_codex_3bm36;
        public static AmmoType.AmmoClip clip_3bm36;
        public static AmmoCodexScriptable ammo_codex_3bm36;
        public static AmmoType ammo_3bm36;
        public static GameObject ammo_3bm36_vis;

        static AmmoType ResolveVanillaAmmo(string codexName, string tempVehicleKey)
        {
            AmmoCodexScriptable[] codices = Resources.FindObjectsOfTypeAll<AmmoCodexScriptable>();
            AmmoType ammo = codices.Where(o => o != null && o.name == codexName).Select(o => o.AmmoType).FirstOrDefault();
            if (ammo != null)
                return ammo;

            if (!string.IsNullOrEmpty(tempVehicleKey))
                AssetUtilApi.LoadVanillaVehicle(tempVehicleKey, temp: true);

            codices = Resources.FindObjectsOfTypeAll<AmmoCodexScriptable>();
            return codices.Where(o => o != null && o.name == codexName).Select(o => o.AmmoType).FirstOrDefault();
        }

        public override void UnloadDynamicAssets()
        {
            if (ammo_3bm25_vis != null)
                Object.DestroyImmediate(ammo_3bm25_vis);
            if (ammo_3bm36_vis != null)
                Object.DestroyImmediate(ammo_3bm36_vis);
        }

        public override void LoadDynamicAssets()
        {
            AmmoType template_3bm20 = ResolveVanillaAmmo("ammo_3BM20", "T55A");
            AmmoType template_3bm28 = ResolveVanillaAmmo("ammo_3BM28", "T80B");

            AmmoClipCodexScriptable clip_3bm20 = Resources.FindObjectsOfTypeAll<AmmoClipCodexScriptable>()
                .FirstOrDefault(c => c != null && c.name == "clip_3BM20");
            AmmoClipCodexScriptable clip_3bm28 = Resources.FindObjectsOfTypeAll<AmmoClipCodexScriptable>()
                .FirstOrDefault(c => c != null && c.name == "clip_3BM28");

            if (template_3bm20 == null)
            {
                MelonLogger.Error("[Ammo_115mm] Could not resolve vanilla ammo_3BM20 (T-55 donor).");
                return;
            }

            if (template_3bm28 == null)
            {
                MelonLogger.Warning("[Ammo_115mm] ammo_3BM28 not found; 3BM36 will use 3BM20 visual.");
                template_3bm28 = template_3bm20;
            }

            // 3BM25 — 100 mm AP for T-55AMV (Upgrade Pack / PIL T-55 pattern). Not a 115 mm round.
            ammo_3bm25 = new AmmoType();
            Util.ShallowCopy(ammo_3bm25, template_3bm20);
            ammo_3bm25.Name = "3BM25 APFSDS-T";
            ammo_3bm25.RhaPenetration = 380f;
            ammo_3bm25.Coeff = 0.23f;

            Util.Coalesce(ref ammo_codex_3bm25);
            ammo_codex_3bm25.AmmoType = ammo_3bm25;
            ammo_codex_3bm25.name = "ammo_3bm25";

            clip_3bm25 = new AmmoType.AmmoClip();
            clip_3bm25.Capacity = 1;
            clip_3bm25.Name = "3BM25 APFSDS-T";
            clip_3bm25.MinimalPattern = new AmmoCodexScriptable[1];
            clip_3bm25.MinimalPattern[0] = ammo_codex_3bm25;

            Util.Coalesce(ref clip_codex_3bm25);
            clip_codex_3bm25.name = "clip_3bm25";
            if (clip_3bm20?.CompatibleWeaponSystems != null)
                clip_codex_3bm25.CompatibleWeaponSystems = clip_3bm20.CompatibleWeaponSystems.ToArray();
            clip_codex_3bm25.ClipType = clip_3bm25;

            ammo_3bm25_vis = Object.Instantiate(template_3bm20.VisualModel);
            ammo_3bm25_vis.name = "3BM25 visual";
            ammo_3bm25.VisualModel = ammo_3bm25_vis;
            ammo_3bm25.VisualModel.GetComponent<AmmoStoredVisual>().AmmoType = ammo_3bm25;
            ammo_3bm25.VisualModel.GetComponent<AmmoStoredVisual>().AmmoScriptable = ammo_codex_3bm25;

            Util.CacheAmmo(ammo_3bm25);

            // 3BM36 — 115 mm AP for T-62MV-1 only. Base T-62MV keeps stock 3BM28 (PIL: never overwrite AP).
            if (SharedAssets.ammo_3bm32 == null)
            {
                MelonLogger.Error("[Ammo_115mm] SharedAssets.ammo_3bm32 missing; 3BM36 not registered.");
                return;
            }

            ammo_3bm36 = new AmmoType();
            Util.ShallowCopy(ammo_3bm36, SharedAssets.ammo_3bm32);
            ammo_3bm36.Name = "3BM36 APFSDS-T";
            ammo_3bm36.RhaPenetration = 535f;
            ammo_3bm36.Caliber = 115f;
            ammo_3bm36.MuzzleVelocity = 1650f;
            ammo_3bm36.SpallMultiplier = 0.7f;
            ammo_3bm36.Coeff = 0.23f;

            Util.Coalesce(ref ammo_codex_3bm36);
            ammo_codex_3bm36.AmmoType = ammo_3bm36;
            ammo_codex_3bm36.name = "ammo_3bm36";

            clip_3bm36 = new AmmoType.AmmoClip();
            clip_3bm36.Capacity = 1;
            clip_3bm36.Name = "3BM36 APFSDS-T";
            clip_3bm36.MinimalPattern = new AmmoCodexScriptable[1];
            clip_3bm36.MinimalPattern[0] = ammo_codex_3bm36;

            Util.Coalesce(ref clip_codex_3bm36);
            clip_codex_3bm36.name = "clip_3bm36";
            if (clip_3bm28?.CompatibleWeaponSystems != null)
                clip_codex_3bm36.CompatibleWeaponSystems = clip_3bm28.CompatibleWeaponSystems.ToArray();
            clip_codex_3bm36.ClipType = clip_3bm36;

            ammo_3bm36_vis = Object.Instantiate(template_3bm28.VisualModel);
            ammo_3bm36_vis.name = "3BM36 visual";
            ammo_3bm36.VisualModel = ammo_3bm36_vis;
            ammo_3bm36.VisualModel.GetComponent<AmmoStoredVisual>().AmmoType = ammo_3bm36;
            ammo_3bm36.VisualModel.GetComponent<AmmoStoredVisual>().AmmoScriptable = ammo_codex_3bm36;

            Util.CacheAmmo(ammo_3bm36);
        }
    }
}