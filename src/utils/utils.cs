#region

using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.SceneManagement;

#endregion

namespace plugin;
public abstract class Utils
{
    public static string GetScene() => SceneManager.GetActiveScene().name;
    public static readonly string userpath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    public static readonly string atmopath = userpath + "\\atmo\\";
    // public static readonly string dumppath = atmopath + "dump\\";
    
    public static List<GameObject> GetAllObjects()
    {
        return [
            ..(Resources.FindObjectsOfTypeAll(typeof(GameObject)) as GameObject[])!
            .Where((go) => (
                go.hideFlags != HideFlags.NotEditable &&
                go.hideFlags != HideFlags.HideAndDontSave &&
                go.transform.root.gameObject.activeInHierarchy
            ))
        ];
    }

}