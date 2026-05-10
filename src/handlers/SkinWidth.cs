using HarmonyLib;
using plugin.features.modules.impl.exploit;

namespace plugin.handlers;

public abstract class SkinWidth {
    public static float Value = 1f;
    
    [HarmonyPatch(typeof(PlayerSetup), nameof(PlayerSetup.ChangeSkinWidth))]
    public class ChangeSkinWidthPatch {
        private static void Prefix(ref float value) {
            if (!ShouldChange()) return;
            value = Value;
        }
    }

    private static bool ShouldChange() {
        // var antiAim = Registry.Get<AntiAim>();
        // if (antiAim.Enabled) return true;
        if (Registry.Get<Collision>().enabled) return true;
        return false;
    }
}