using GHPC.Weaponry;
using GHPC.Weapons;
using MelonLoader;
using ModUtil;
using System.Linq;
using UnityEngine;
using VanillaAssetUtil.AssetUtil;

namespace Fulda1989
{
    internal class USA_Ammo_Assets : Module
    {
        public static AmmoType ammo_APFSDS;
        public static AmmoType ammo_HEAT;

        public override void LoadDynamicAssets()
        {
            AssetUtilApi.LoadVanillaVehicle("M1IP", temp: true);

            var clipCodexes = Resources.FindObjectsOfTypeAll<AmmoClipCodexScriptable>();

            var m833 = clipCodexes.FirstOrDefault(o => o.name == "clip_M833");
            var m456 = clipCodexes.FirstOrDefault(o => o.name == "clip_M456");

            ammo_APFSDS = m833?.ClipType?.MinimalPattern?.FirstOrDefault()?.AmmoType;
            ammo_HEAT = m456?.ClipType?.MinimalPattern?.FirstOrDefault()?.AmmoType;

            if (ammo_APFSDS == null)
                MelonLogger.Error("[105MM USA] Could not find the M833 ammunition type.");

            if (ammo_HEAT == null)
                MelonLogger.Error("[105MM USA] Could not find the M456 ammunition type.");

            MelonLogger.Msg($"[105MM USA] M833 visual: {(ammo_APFSDS?.VisualModel != null)}");
            MelonLogger.Msg($"[105MM USA] M456 visual: {(ammo_HEAT?.VisualModel != null)}");
        }
    }
}