using System.Linq;
using System.Reflection;
using Steamworks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace plugin.features.modules.impl.player;

public class Rainbow() : Module("Rainbow", Category.PLAYER, "", KeyCode.None) {
    public static bool enabled = false;
    public static object inst;
    public static Color color = Color.white;

    private static float _hueShiftSpeed = 0.2f;
    private static float _saturation = 1f;
    private static float _value = 1f;

    private static MethodInfo mi;

    public override void OnUpdate()
    {
        if (!enabled) return;

        if (inst == null || mi == null)
        {
            if (SceneManager.GetActiveScene().name == "HomeScene") {
                inst = SceneManager.GetActiveScene().GetRootGameObjects()
                    .First(go => go.name.Contains("HomeSceneRoot_ForLightBaking!!!!"))
                    .transform
                    .Find("ColorCauldron")
                    .GetComponent<ColorCauldron>();
                mi = inst.GetType()
                    .GetMethod("CmdChangePlayerColor", BindingFlags.Instance | BindingFlags.NonPublic);
                //colorCauldron = GameObject.FindObjectsOfType<ColorCauldron>().First(c => c.isActiveAndEnabled);
            } else {
                foreach (PlayerCustomization playerCustomization in Object.FindObjectsByType<PlayerCustomization>(FindObjectsSortMode.None))
                {
                    if (playerCustomization.isLocalPlayer)
                    {
                        inst = playerCustomization;
                        mi = playerCustomization.GetType()
                            .GetMethod("CmdChangePlayerColor", BindingFlags.Instance | BindingFlags.NonPublic);
                        break;
                    }
                }
            }
            return;
        }

        //color += Time.deltaTime * 0.2f;
        //var hsv = Color.HSVToRGB(color, 1, 1);
        float amountToShift = _hueShiftSpeed * Time.deltaTime;
        color = ShiftHueBy(color, amountToShift);
        CSteamID steamid = SteamUser.GetSteamID();

        if (mi == null || steamid == null)
        {
            Debug.Log($"{mi} | {steamid}");
            return;
        }
        mi.Invoke(inst, [steamid.m_SteamID, color]);
        Debug.Log("shift1");
    }

    private static Color ShiftHueBy(Color color, float amount)
    {
        Color.RGBToHSV(color, out float hue, out float sat, out float val);

        hue += amount;
        sat = _saturation;
        val = _value;

        return Color.HSVToRGB(hue, sat, val);
    }
}