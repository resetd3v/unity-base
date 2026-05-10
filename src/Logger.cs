#region

using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.SceneManagement;

#endregion

namespace plugin;

// thanks shadow :3
public class Logger {
    public static readonly ManualLogSource Log = new("strap");
    
    private static void Output(string prefix, string color, object content) {
    }

    public static void Info(object content) => Output("INFO", "#6bd5ff", content);
    public static void Warn(object content) => Output("WARN", "#ffd678", content);
    public static void Error(object content) => Output("ERROR", "#ff4a4a", content);

    public static void Debug(object content) {
        Output("DEBUG", "#a8a8a8", content);
    }
}