using System;
using System.Collections.Generic;
using System.Reflection;
using ComputerysModdingUtilities;
using HarmonyLib;
using Steamworks;
using TMPro;
using UnityEngine;

namespace plugin.features.modules.impl.player;
public class Restrictions()
    : Module("Restrictions", Category.PLAYER, "Removes \"Restrictions\" the player has", KeyCode.Question, true) {
    // prob better way
    private static bool hooksEnabled;

    public override void OnStart()
    {
        if (enabled) OnEnable();
    }

    public override void OnEnable()
    {
        hooksEnabled = true;
        Logger.Info("restrictions enabled");
    }

    public override void OnDisable()
    {
        hooksEnabled = false;
        Logger.Info("restrictions disabled");
    }

    public override void OnUpdate()
    {
        // prob not needed
        hooksEnabled = enabled;
        if (FirstPersonController.instance)
        {
            MethodInfo dm = FirstPersonController.instance.GetType().GetMethod("AboubiPlayServer",
                BindingFlags.NonPublic | BindingFlags.Instance);
            if (dm == null) return;
            // dm.Invoke(FirstPersonController.instance, [2]);
        }
        // FirstPersonController.instance?.maxWallJumps = Int32.MaxValue;
    }
    
    
    [HarmonyPatch(typeof(TMP_Dropdown), "get_value")]
    public class PlayerPatch
    {
        public static void Postfix(ref int __result)
        {
            if (!hooksEnabled) return;

            __result = 10;
            // Logger.Info($"players: {__result}");
            //eturn true;
        }
    }
    
    [HarmonyPatch(typeof(SteamLobby), "OnLobbyEntered")]
    public class LobbyPatch
    {
        public static void Prefix(ref LobbyEnter_t callback)
        {
            if (!hooksEnabled) return;
            
            Logger.Info($"lobby -> {callback.m_ulSteamIDLobby} | {callback}");
            // callback.m_EChatRoomEnterResponse = EChatRoomEnterResponse.k_EChatRoomEnterResponseSuccess;
            //eturn true;
        }
    }
    
    [HarmonyPatch(typeof(SteamMatchmaking), nameof(SteamMatchmaking.SetLobbyMemberLimit))]
    public class PlayerPatch2
    {
        public static void Prefix(ref int cMaxMembers)
        {
            if (!hooksEnabled) return;

            // cMaxMembers = -1;
            cMaxMembers = 10;
            Logger.Info($"players2: {cMaxMembers}");
            //eturn true;
        }
    }
    
    [HarmonyPatch(typeof(SteamLobby), "OnLobbyKicked")]
    public class AntiBanPacket
    {
        private static bool Prefix()
        {
            if (!hooksEnabled) return true;
            Logger.Info($"antiban method. $$$");
            return false;
            //eturn true;
        }
    }
    
    [HarmonyPatch(typeof(ClientInstance), nameof(ClientInstance.KickSelf))]
    public class AntiBanPacket2
    {
        private static bool Prefix()
        {
            if (!hooksEnabled) return true;
            Logger.Info($"antiban2 method. $$$");
            return false;
            //eturn true;
        }
    }
    
    [HarmonyPatch(typeof(SteamMatchmaking), nameof(SteamMatchmaking.GetLobbyData))]
    public class AntiBanPacket3
    {
        private static void Postfix(CSteamID steamIDLobby, string pchKey, ref string __result)
        {
            if (!hooksEnabled || pchKey != SteamUser.GetSteamID().ToString()) return;
            Logger.Info($"retard antiban method. $$$");
            Logger.Info($"lobby - {steamIDLobby} - {__result}");
            __result = "";
        }
    }
    
    [HarmonyPatch(typeof(FirstPersonController), "HandleTimers")]
    public class FPSPatch
    {
        private static void Postfix(FirstPersonController __instance)
        {
            if (!hooksEnabled) return;
            
            FieldInfo fi = __instance.GetType().GetField("slideTimer",
                BindingFlags.NonPublic | BindingFlags.Instance);
            if (fi != null)
            {
                fi.SetValue(__instance, float.MaxValue);
            }
            
            FieldInfo fi2 = __instance.GetType().GetField("slideResetTimer",
                BindingFlags.NonPublic | BindingFlags.Instance);
            if (fi2 != null)
            {
               fi2.SetValue(__instance, float.MaxValue);
            }
        }
    }
    
    // [HarmonyPatch(typeof(FirstPersonController), "Update")]
    // public class WJPatch
    // {
    //     private static void Postfix(FirstPersonController __instance)
    //     {
    //         if (!hooksEnabled) return;
    //         __instance.maxWallJumps = int.MaxValue;
    //         __instance.wallJumpFactor = 2f;
    //         // Logger.Info($"wj method. $$$");
    //     }
    // }
    
    [HarmonyPatch(typeof(Weapon), nameof(Weapon.WeaponUpdate))]
    public class WJPatch
    {
        private static void Prefix(Weapon __instance)
        {
            if (!hooksEnabled) return;
            __instance.maxWallJumps = int.MaxValue;
            __instance.wallJumpFactor = 5f;
            // Logger.Info($"wj method. $$$");
        }
    }
    
    // [HarmonyPatch(typeof(FirstPersonController), "OnControllerColliderHit")]
    // public class WJPatch
    // {
    //     private static void Prefix(FirstPersonController __instance)
    //     {
    //         if (!hooksEnabled) return;
    //         __instance.maxWallJumps = int.MaxValue;
    //         // Logger.Info($"wj method. $$$");
    //     }
    // }
    
    // [HarmonyPatch(typeof(Weapon), "get_maxWallJumps")]
    // public class WJPatch
    // {
    //     public static void Prefix(ref int __result)
    //     {
    //         if (!hooksEnabled) return;
    //         __result = int.MaxValue;
    //         // Logger.Info($"wj method. $$$");
    //     }
    // }
}