#region

using System.IO;
using plugin.features.modules;
using UnityEngine;
using MemoryStream = System.IO.MemoryStream;

#endregion

namespace plugin.handlers;

public class Inject() : Module("Inject", Category.AUTOSTART, "", true) {
    private static readonly string _debugFilepath = Utils.atmopath + "bruh.bundle";
        
    public static GameObject atmoGO;

    public override void OnStart()
    {
        byte[] buf;

        if (Config.debug)
        {
            if (!File.Exists(_debugFilepath))
            {
                Logger.Error($"failed to find atmo bundle file -> {_debugFilepath}");
                return;
            }
            buf = File.ReadAllBytes(_debugFilepath);
            Logger.Info($"found atmo bundle file -> {_debugFilepath}");
            if (!InjectBundle(buf))
            {
                Logger.Error($"failed to inject bundle -> {_debugFilepath}");
            }
            return;
        }
            
        // retrieve from communicaiton instead here
    }

    private static bool InjectBundle(byte[] bundleBytes)
    {
        // read from websocket soon:tm:
        var stream = new MemoryStream(bundleBytes);
        AssetBundle bundle = AssetBundle.LoadFromStream(stream);
        if (!bundle)
        {
            Logger.Error($"failed to load atmo bundle -> {_debugFilepath}");
            return false;
        }

        //api.PushUnityObject(luaState, bundle);
        stream.Close();

        Logger.Info($"attempting go load -> {bundle.name}");
        var atmoBundleGO = bundle.LoadAsset<GameObject>("UI");
        if (!atmoBundleGO)
        {
            Logger.Error($"failed to load atmo go -> {bundle.name}");
            return false;
        }

        //foreach (GameObject go in atmoGO)
        {
            Logger.Info($"loaded atmo go -> {atmoBundleGO.name}");
            atmoGO = Object.Instantiate(atmoBundleGO);
            Logger.Info($"init go success!!!1!!1 :3 {atmoGO.name}");
            Object.DontDestroyOnLoad(atmoGO);
        }
        return true;
    }
}