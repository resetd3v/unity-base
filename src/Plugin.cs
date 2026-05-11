#region

using System.Net.WebSockets;
using System.Threading;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.Mono;
using plugin.features.modules.impl;
using HarmonyLib;
using plugin.events;
using plugin.handlers;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

#endregion

namespace plugin;

[BepInPlugin(GUID, MODNAME, VERSION)]
public class Plugin : BaseUnityPlugin
{
    public const string
        MODNAME = "strapped",
        AUTHOR = "reset",
        GUID = "wtf." + AUTHOR + "." + MODNAME,
        VERSION = "2.1.2";
    
    public void Awake()
    {
        plugin.Logger.Info("Plugin Init");

        Strapped.pluginGO = gameObject;
        Strapped.Initialize(this);
    }
    
    // public override void Load()
    // {
    //     Log.LogMessage("Plugin Init");
    //     
    //     Utils.Log = Log;
    //     Strapped.Log = Log;
    //     Strapped.pluginGO = gameObject;
    //     
    //     Strapped.Initialize(this);
    // }
}

public class Strapped : MonoBehaviour
{
    public static Harmony Harmony = new(Plugin.GUID);
    public static GameObject pluginGO;
    public static Strapped pluginComp;

    public Communication com;

    public static void Initialize(Plugin plugin)
    {
        pluginComp = pluginGO.AddComponent<Strapped>();
        pluginComp.hideFlags = HideFlags.HideAndDontSave;
        DontDestroyOnLoad(pluginComp.gameObject);
        pluginGO = pluginComp.gameObject;
        Logger.Info($"Plugin Component Init ${pluginComp}");
    }

    private void Awake()
    {
        Logger.Info($"{Plugin.GUID} Init");
        //var harmony = new Harmony(GUID);
        hideFlags = HideFlags.HideAndDontSave;
        DontDestroyOnLoad(gameObject);
        pluginGO = gameObject;
    }
    
    private void OnDestroy()
    {
        //com?.Close();
    }
    
    private void Start()
    {
        Logger.Info($"{Plugin.GUID} loaded");
        Harmony.PatchAll();
        
        //com = pluginGO.AddComponent<Communication>();
        //com = new Communication();
        //com.Init(Config.wsUrl);
        
        // hacky
        /*bool comInit = false;
        int timeout = 5000;
        int elapsed = 0;
        int checkInterval = 1;

        while (com.ws.State != WebSocketState.Open && elapsed < timeout)
        {
            if ((timeout - elapsed) % 1000 == 0) Logger.Info($"[comm] waited for {elapsed}ms (remaining: {timeout - elapsed}ms)");
            comInit = com.ws.State == WebSocketState.Open;
            if (comInit) break;
            
            Thread.Sleep(checkInterval);
            elapsed += checkInterval;
        }
        Logger.Info($"[comm] found comm in {elapsed}ms");
        
        comInit = com.ws.State == WebSocketState.Open;
        if (!comInit)
        {
            Logger.Error($"com failed {com.ws.State}");
            if (!Config.debug)
            {
                Logger.Error($"quitting! com failed");
                this.Destroy();
                return;
            }
        }*/
        
        
        SceneManager.sceneLoaded += (UnityAction<Scene, LoadSceneMode>)Registry.OnSceneLoaded;
        Registry.Init();
        //foreach(Inject module in ModuleManager.modules.Where(module => module.name == "Inject")) DontDestroyOnLoad(module.atmoGO);
    }

    private void Update()
    {
        UpdateInput();
        Events.Post<Events.OnUpdate>();
    }

    private void OnGUI()
    {
        Events.Post<Events.OnRender>();
    }

    private void UpdateInput() {
        Registry.OnInput();
        Events.Post<Events.OnInput>();
    }
}