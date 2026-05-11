using SRDebugger.Services;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace plugin.features.modules.impl.dev;
public class DevTools() : Module("Dev Tools", Category.DEV, "", KeyCode.None, true) {
    public override void OnSceneChange(Scene scene, LoadSceneMode mode) {
        Debug.Log("Loaded dev tools");
        InputEvents.SetDevMode(false);
        InputEvents.SetDevMode(true);
        if (!SRDebug.IsInitialized)
        {
            SRDebug.Init();
        }
        IDebugService instance = SRDebug.Instance;
        instance.IsTriggerEnabled = true;
        instance.IsTriggerErrorNotificationEnabled = true;
    }
}