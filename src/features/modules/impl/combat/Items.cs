using HarmonyLib;
using UnityEngine;

namespace plugin.features.modules.impl.combat;

public class Items() : Module("Test", Category.COMBAT, "", KeyCode.None)  {
    public static bool hardBat = false;
    [HarmonyPatch(typeof(Bat), "CmdHitPlayer")]
    class BatKB
    {
        static void Prefix(ref float falldown)
        {
            if (!hardBat) return;
            falldown = 99f;
        }
    }

    public static bool hardGun = false;
    public static bool kbGun = false;
    [HarmonyPatch(typeof(QuotaGun), "CmdShootPlayer")]
    class GunKB
    {
        static void Prefix(ref Vector3 dir)
        {
            if (kbGun)
                dir = new Vector3(0, 99, 0);
            if (hardGun)
                dir = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
               
        }
    }
}