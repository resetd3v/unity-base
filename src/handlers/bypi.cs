using HarmonyLib;
using Mirror;
using plugin.features.modules;
using Steamworks;
using UnityEngine;
using UnityEngine.SceneManagement;
using Module = plugin.features.modules.Module;

namespace plugin.handlers;
public class Bypi() : Module("Bypi", Category.AUTOSTART, "", true) {
    #region
    public static GameObject maow = new("bruh");
    #endregion

    public override void OnStart()
    {
        #region
        Object.DontDestroyOnLoad(maow);
        // maow.AddComponent<PlayerTracker>();
        #endregion
    }

    [HarmonyPatch(typeof(Application), "get_isEditor")]
    class Patch
    {
        static void Postfix(ref bool __result) => __result = true;
    }
    
    [HarmonyPatch(typeof(SteamApps), nameof(SteamApps.BIsDlcInstalled))]
    class SryPatch4
    {
        static void Postfix(ref bool __result)
        {
            __result = true;
        }
    }
}