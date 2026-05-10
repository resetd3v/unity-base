using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using BepInEx.Logging;
using FishNet.Component.Animating;
using FishNet.Component.Transforming;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Object.Synchronizing;
using FishNet.Object.Synchronizing.Internal;
using FishNet.Serializing;
using FishNet.Transporting;
using HarmonyLib;
using plugin;
using plugin.features.modules;
using Steamworks;
using UnityEngine;
using Logger = BepInEx.Logging.Logger;
using Module = plugin.features.modules.Module;

namespace plugin.features.modules.impl.dev;

public class NetVarDump() : Module("netvar dump", Category.DEV, "dump all netvars", KeyCode.B) {

    private static bool dumpEnabled;
    public override void OnEnable() => dumpEnabled = enabled;
    public override void OnDisable() => dumpEnabled = enabled;
    
    private static void NVChangeHook<T>(FieldInfo field, SyncVar<T> instance, T prev, T next, bool sServer)
    {
        if (!dumpEnabled || field == null) return;
        Logger.Debug($"{{NETVAR-CHANGE}} [{field.Name}] ({typeof(T)}) {(prev != null ? prev.ToString() : "null")} -> {(next != null ? next.ToString() : "null")}");
    }
    
    [HarmonyPatch(typeof(NetworkBehaviour), "RegisterSyncType")]
    public class SyncPatch
    {
        public static async void Postfix(object __instance, SyncBase sb, uint index)
        {
            try
            {
                if (!dumpEnabled || __instance == null) return;
            
                Type type = sb.GetType().GetGenericArguments()[0];
    
                MethodInfo mi = sb.GetType().GetMethod("GetValue", BindingFlags.Public | BindingFlags.Instance);
                var value = mi?.Invoke(sb, [true]);
                FieldInfo field = await GetField(__instance, index);
                if (field == null) return;

                // hook onchange
                object val = field.GetValue(__instance);
                MethodInfo subscribeMethod = typeof(NetVarDump).GetMethod(nameof(SubscribeToChange), BindingFlags.NonPublic | BindingFlags.Static);
                if (subscribeMethod != null)
                {
                    MethodInfo genericSubscribeMethod = subscribeMethod.MakeGenericMethod(type);
                    genericSubscribeMethod.Invoke(null, [val, field]);
                }
            
                Logger.Debug($"{{NETVAR-CTOR}} [{__instance.GetType().FullName}] ({type}) {field.Name} -> {value ?? "null"}");
            }
            catch (Exception)
            {
                // ignored
            }
        }
    }
    
    private static void SubscribeToChange<T>(SyncVar<T> val, FieldInfo field)
    {
        var eventDelegate = val.GetType().GetEvent("OnChange");
        if (eventDelegate == null) return;
        MethodInfo addMethod = eventDelegate.GetAddMethod();
        // Action<T, T, bool> handler = NVChangeHook;
        void Handler(T prev, T next, bool asServer) => NVChangeHook(field, val, prev, next, asServer);
        addMethod.Invoke(val, [(Action<T, T, bool>)Handler]);
    }
    
    // bad, refer to NetVarDump.shit.cs
    private static async Task<FieldInfo> GetField(object instance, uint index) {
        await Task.Delay(75);
        var fi = instance.GetType().GetFields();
        foreach (FieldInfo cur in fi)
        {
            if (cur.FieldType.FullName == null || !cur.FieldType.FullName.ToLower().Contains("syncvar")) continue;
            SyncBase val = (SyncBase)cur.GetValue(instance);
            if (val == null) continue;
            // Atmosphere.Logger.Info(cur.FieldType.FullName);
            // Atmosphere.Logger.Info(val.SyncIndex);
            if (val.SyncIndex == index)
                return cur;
        }
        return null;
    }
}