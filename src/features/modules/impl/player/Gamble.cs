using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace plugin.features.modules.impl.player;

public class Gamble {
    public static bool bjReveal = false;
    [HarmonyPatch(typeof(Card), "UserCode_RpcSetFaceDown__Boolean")]
    class CardDown
    {
        static void Prefix(ref bool faceDown)
        {
            if (!bjReveal) return;
            //Core.LOGGER.Msg("card bypass");
            faceDown = false;
        }
    }

    public static void RevealTiles()
    {
        foreach (var obj in Cache.minesweepers)
        {
            Type type = ((Minesweeper)obj).GetType();
            List<MinesweeperTile> tiles = type.GetField("tiles")?.GetValue(((Minesweeper)obj)) as List<MinesweeperTile>;
            Debug.Log($"tile - ${obj.name} | ${tiles.Count}");
            for (int i = 0; i < tiles.Count; i++)
            {
                MinesweeperTile tile = tiles[i];
                HashSet<int> _mineIndexes = type.GetField("_mineIndexes").GetValue(((Minesweeper)obj)) as HashSet<int>;
                //tiles[i].ServerSetMine(_mineIndexes.Contains(i));
                tile.GetType().GetMethod("UserCode_RpcSetMine__Boolean").Invoke(tile, [true]);
            }
        }
    }

    [HarmonyPatch(typeof(Minesweeper), "DeserializeSyncVars")]
    class MinesweeperReveal
    {
        static void Prefix()
        {
            RevealTiles();
        }
    }
}