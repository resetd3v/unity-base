using System;
using System.Linq;
using System.Reflection;
using plugin.features.modules;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace plugin.events;

public abstract class Events
{
    public delegate void OnUpdate();
    public static event OnUpdate onUpdate;
    public static void PostOnUpdate() => onUpdate?.Invoke();
    
    public delegate void OnStart();
    public static event OnStart onStart;
    public static void PostOnStart() => onStart?.Invoke();
    
    public delegate void OnRender();
    public static event OnRender onRender;
    public static void PostOnRender() => onRender?.Invoke();
    
    public delegate void OnInput();
    public static event OnInput onInput;
    public static void PostOnInput() => onInput?.Invoke();
    
    public delegate void OnSceneChange(Scene scene, LoadSceneMode mode);
    public static event OnSceneChange onSceneChange;
    public static void PostOnSceneChange(Scene scene, LoadSceneMode mode) => onSceneChange?.Invoke(scene, mode);
    
    public static void Post<T>(object[] args = null)
    {
        // ((Delegate) typeof(Events)
        //     .GetFields().ToList()
        //     .Find(field => field.FieldType == typeof(T))
        //     .GetValue(null))?
        //     .DynamicInvoke(args);

        // EventInfo ei = typeof(Events)
        //     .GetEvents().ToList()
        //     .Find(field => field.EventHandlerType == typeof(T));
        // ei.GetRaiseMethod().Invoke(null, args);
        
        var field = typeof(Events)
            .GetFields(BindingFlags.Static | BindingFlags.NonPublic)
            .FirstOrDefault(f => f.FieldType == typeof(T));
        ((Delegate)field?.GetValue(null))?.DynamicInvoke(args);
    }
}
