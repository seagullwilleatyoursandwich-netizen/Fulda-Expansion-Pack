using GHPC;
using GHPC.Effects.Voices;
using GHPC.Vehicle;
using UnityEngine;

namespace Fulda1989
{
    // This soviet crew voice is from a T-62 donor which uses a manual loader!
    internal static class SovietManualLoaderCrewVoice
    {
        public static void Apply(Vehicle vic, CrewVoiceHandler.ReloaderType reloadType = CrewVoiceHandler.ReloaderType.Manual)
        {
            if (vic == null || SharedAssets.crew_voice_donor_soviet_manual_loader == null)
                return;

            Transform eastGermanVoice = vic.transform.Find("DE Tank Voice");
            if (eastGermanVoice != null)
                eastGermanVoice.gameObject.SetActive(false);

            GameObject voiceRoot = Object.Instantiate(SharedAssets.crew_voice_donor_soviet_manual_loader, vic.transform);
            voiceRoot.transform.localPosition = Vector3.zero;
            voiceRoot.transform.localEulerAngles = Vector3.zero;

            CrewVoiceHandler handler = voiceRoot.GetComponent<CrewVoiceHandler>();
            if (handler != null)
            {
                if (vic._chassis is NwhChassis nwh)
                    handler._chassis = nwh;
                handler._reloadType = reloadType;
                vic._crewVoiceHandler = handler;
            }

            voiceRoot.SetActive(true);
        }
    }
}