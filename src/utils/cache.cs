using System.Linq;
using UnityEngine;

namespace plugin;

public static class Cache
{
    public static GameObject selfPlayer = GameObject.FindObjectsByType<PlayerController>(FindObjectsSortMode.None).FirstOrDefault(p => p.isLocalPlayer)?.gameObject;
    public static Minesweeper[] minesweepers;
    public static GameObject aimTarg;
}