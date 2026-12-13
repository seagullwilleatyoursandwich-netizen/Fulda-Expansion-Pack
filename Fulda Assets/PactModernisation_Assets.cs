using MelonLoader;
using MelonLoader.Utils;
using ModUtil;
using System.IO;
using UnityEngine;

namespace Fulda1989
{
    public class PactModernisation_Assets : Module
    {
        public const string SkirtsPath = "HULL K1/HULL MISC/SKIRTS";
        public const string Skirtpath2 = "HULL K1/HULL MISC/SKIRTS (1)";

        internal static GameObject t62mv_full;
        internal static GameObject t55amv_full;

        public override void LoadStaticAssets()
        {
            string t62Path = Path.Combine(MelonEnvironment.ModsDirectory, "Fulda1989", "t62mv");
            if (File.Exists(t62Path))
            {
                AssetBundle t62Bundle = AssetBundle.LoadFromFile(t62Path);
                if (t62Bundle == null)
                {
                    MelonLogger.Error($"[PactModernisation_Assets] Failed to load bundle: {t62Path}");
                }
                else
                {
                    t62mv_full = t62Bundle.LoadAsset<GameObject>("t62mv_full");
                    if (t62mv_full == null)
                    {
                        MelonLogger.Error("[PactModernisation_Assets] Missing prefab 't62mv_full' in t62mv bundle");
                    }
                    else
                    {
                        Util.SetupFLIRShaders(t62mv_full);
                        t62mv_full.hideFlags = HideFlags.DontUnloadUnusedAsset;
                    }
                }
            }

            string t55Path = Path.Combine(MelonEnvironment.ModsDirectory, "Fulda1989", "t55amv");
            if (File.Exists(t55Path))
            {
                AssetBundle t55Bundle = AssetBundle.LoadFromFile(t55Path);
                if (t55Bundle == null)
                {
                    MelonLogger.Error($"[PactModernisation_Assets] Failed to load bundle: {t55Path}");
                }
                else
                {
                    t55amv_full = t55Bundle.LoadAsset<GameObject>("t55amv_full");
                    if (t55amv_full == null)
                    {
                        MelonLogger.Error("[PactModernisation_Assets] Missing prefab 't55amv_full' in t55amv bundle");
                    }
                    else
                    {
                        Util.SetupFLIRShaders(t55amv_full);
                        t55amv_full.hideFlags = HideFlags.DontUnloadUnusedAsset;
                    }
                }
            }
        }

        public override void LoadDynamicAssets()
        {
            ApplyT80bSkirtMaterial(t62mv_full);
            ApplyT80bSkirtMaterial(t55amv_full);
        }

        public static void ApplyT80bSkirtMaterial(GameObject kitRoot)
        {
            if (kitRoot == null || SharedAssets.t80b_mat == null)
                return;

            bool applied = false;
            foreach (string path in new[] { SkirtsPath, Skirtpath2 })
            {
                Transform skirts = kitRoot.transform.Find(path);
                if (skirts == null)
                    continue;

                MeshRenderer renderer = skirts.GetComponent<MeshRenderer>();
                if (renderer == null)
                    continue;

                renderer.sharedMaterial = SharedAssets.t80b_mat;
                applied = true;
            }

            if (!applied)
                MelonLogger.Warning($"[PactModernisation_Assets] Missing skirt mesh ({SkirtsPath} / {Skirtpath2}) on pact modernisation kit '{kitRoot.name}'.");
        }
    }
}