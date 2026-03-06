using BepInEx;
using GorillaLibrary.Attributes;
using HMM.Patches;

namespace HMM
{
    [System.ComponentModel.Description(PluginInfo.Description)]
    [BepInPlugin(PluginInfo.GUID, PluginInfo.Name, PluginInfo.Version)]
    [BepInDependency("dev.gorillalibrary")]
    [ModdedGamemode]
    public class HarmonyPatches : BaseUnityPlugin
    {
        public static bool inModdedRoom = false;

        [ModdedGamemodeJoin]
        private void OnModdedGamemodeJoin()
        {
            inModdedRoom = true;
        }

        [ModdedGamemodeLeave]
        private void OnModdedGamemodeLeave()
        {
            inModdedRoom = false;
        }

        private void Awake() =>
            GorillaTagger.OnPlayerSpawned(OnPlayerSpawned);

        public void OnPlayerSpawned() =>
            PatchHandler.PatchAll();
    }
}
