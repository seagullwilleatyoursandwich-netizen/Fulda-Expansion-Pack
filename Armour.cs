using GHPC.Equipment;
using UnityEngine;

namespace Fulda1989
{
    public class Armour
    {
        internal static bool done = false;
        public static ArmorCodexScriptable eber;
        public static ArmorCodexScriptable vorschlaghammer;
        public static ArmorCodexScriptable ctech;
        public static ArmorCodexScriptable UfpFiveLayer;
        public static ArmorCodexScriptable UfpFourLayer;

        public static void Init()
        {
            if (done) return;

            eber = ScriptableObject.CreateInstance<ArmorCodexScriptable>();
            eber.name = "Eber composite";
            ArmorType ebercomposite= new ArmorType();
            ebercomposite.Name = "Eber composite";
            ebercomposite.CanRicochet = true;
            ebercomposite.CanShatterLongRods = true;
            ebercomposite.NormalizesHits = true;
            ebercomposite.ThicknessSource = ArmorType.RhaSource.Multipliers;
            ebercomposite.SpallAngleMultiplier = 0.9f;
            ebercomposite.SpallPowerMultiplier = 0.7f;
            ebercomposite.RhaeMultiplierCe = 2.4f;
            ebercomposite.RhaeMultiplierKe = 1f;
            ebercomposite.CrushThicknessModifier = 1f;
            eber.ArmorType = ebercomposite;

            vorschlaghammer = ScriptableObject.CreateInstance<ArmorCodexScriptable>();
            vorschlaghammer.name = "Vorschlaghammer composite";
            ArmorType vorschlag = new ArmorType();
            vorschlag.Name = "Vorschlaghammer composite";
            vorschlag.CanRicochet = true;
            vorschlag.CanShatterLongRods = true;
            vorschlag.NormalizesHits = true;
            vorschlag.ThicknessSource = ArmorType.RhaSource.Multipliers;
            vorschlag.SpallAngleMultiplier = 0.8f;
            vorschlag.SpallPowerMultiplier = 0.5f;
            vorschlag.RhaeMultiplierCe = 2.25f;
            vorschlag.RhaeMultiplierKe = 1f;
            vorschlag.CrushThicknessModifier = 1f;
            vorschlaghammer.ArmorType = vorschlag;

            ctech = ScriptableObject.CreateInstance<ArmorCodexScriptable>();
            ctech.name = "C-Tech composite";
            ArmorType ctec = new ArmorType();
            ctec.Name = "C-Tech composite";
            ctec.CanRicochet = true;
            ctec.CanShatterLongRods = true;
            ctec.NormalizesHits = true;
            ctec.ThicknessSource = ArmorType.RhaSource.Multipliers;
            ctec.SpallAngleMultiplier = 0.9f;
            ctec.SpallPowerMultiplier = 0.7f;
            ctec.RhaeMultiplierCe = 1.5f;
            ctec.RhaeMultiplierKe = 0.9f;
            ctec.CrushThicknessModifier = 1f;
            ctech.ArmorType = ctec;

            UfpFiveLayer = ScriptableObject.CreateInstance<ArmorCodexScriptable>();
            UfpFiveLayer.name = "5-layer upper glacis array";
            ArmorType ufp5layer = new ArmorType();
            ufp5layer.Name = "5-layer upper glacis array";
            ufp5layer.CanRicochet = true;
            ufp5layer.CanShatterLongRods = true;
            ufp5layer.NormalizesHits = true;
            ufp5layer.ThicknessSource = ArmorType.RhaSource.Multipliers;
            ufp5layer.SpallAngleMultiplier = 0.9f;
            ufp5layer.SpallPowerMultiplier = 0.7f;
            ufp5layer.RhaeMultiplierCe = 1.8f;
            ufp5layer.RhaeMultiplierKe = 1.3f;
            ufp5layer.CrushThicknessModifier = 1f;
            UfpFiveLayer.ArmorType = ufp5layer;

            UfpFourLayer = ScriptableObject.CreateInstance<ArmorCodexScriptable>();
            UfpFourLayer.name = "4-layer upper glacis array";
            ArmorType ufp4layer = new ArmorType();
            ufp4layer.Name = "4-layer upper glacis array";
            ufp4layer.CanRicochet = true;
            ufp4layer.CanShatterLongRods = true;
            ufp4layer.NormalizesHits = true;
            ufp4layer.ThicknessSource = ArmorType.RhaSource.Multipliers;
            ufp4layer.SpallAngleMultiplier = 0.9f;
            ufp4layer.SpallPowerMultiplier = 0.7f;
            ufp4layer.RhaeMultiplierCe = 1.35f;
            ufp4layer.RhaeMultiplierKe = 1f;
            ufp4layer.CrushThicknessModifier = 1f;
            UfpFourLayer.ArmorType = ufp4layer;

            done = true;
        }
    }
}