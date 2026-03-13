using BepInEx;
using BepInEx.Logging;
using SPTClientModExamples.Patches;

namespace SPTClientModExamples
{
    [BepInPlugin("SPTClientModExamples.NikitaVoice", "NikitaVoice", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource LogSource;

        private void Awake()
        {
            LogSource = Logger;
            LogSource.LogInfo("[NikitaVoice] Plugin loaded!");

            new NikitaVoicePatch().Enable();
        }
    }
}
