#region

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx.Unity.Mono;
using plugin.features.commands;
using plugin.handlers;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using Module = plugin.features.modules.Module;

#endregion

namespace plugin.handlers;

public static class Registry
{
    public static List<Module> modules = new();
    public static List<Command> commands = new();
    public static List<Module> eventTargets = new();

    public static void Init()
    {
        Register();
        Utils.Log.LogInfo($"registered: {modules.Count} modules | {commands.Count} cmds");
    }
    
    private static void Register()
    {
        modules.AddRange(GetType<Module>().Select(type => (Module)Activator.CreateInstance(type)));
        commands.AddRange(GetType<Command>().Select(type => (Command)Activator.CreateInstance(type)));
        eventTargets.AddRange(modules.Where(module => module.moduleEnabled).Select(RegisterEvent));
    }

    // notes to remember after smoke break
    // reflection to find module files | maybe copy and use harmonypatch annotiation? make module info annotation
    public static Type[] GetType<T>()
    {
        Assembly thisAssembly = Assembly.GetExecutingAssembly();
        return thisAssembly.GetTypes().Where(type => type.BaseType == typeof(T)).ToArray();
    }
    
    public static Module RegisterEvent(Module target)
    {
        if (eventTargets.Contains(target)) return target;
        
        typeof(Events)
                .GetEvents().ForEachParallel(eventTarget => eventTarget.GetAddMethod().Invoke(null, [target.OnUpdate]));
        
        eventTargets.Add(target);
        return target;
    }
    
    public static Module UnregisterEvent(Module target)
    {
        if (!eventTargets.Contains(target)) return target;
        
        typeof(Events)
            .GetEvents().ForEachParallel(eventTarget => eventTarget.GetRemoveMethod().Invoke(null, [target.OnUpdate]));
        
        eventTargets.Remove(target);
        return target;
    }
    
    
    private static void UpdateCache()
    {
        //if (!Cache.selfPlayer) Cache.selfPlayer = Settings.Instance.localPlayer?.gameObject;
        Cache.selfPlayer = Settings.Instance.localPlayer?.gameObject;
    }

    // fire foreach event system (i really should hook certain events for performance to not enum thru gameobjects)
    public static void OnStart()
    {
        SceneManager.sceneLoaded += (UnityAction<Scene, LoadSceneMode>)OnSceneLoaded;
        foreach (var module in modules) module.OnStart(); //.Where(module => module.moduleEnabled)
    }

    public static void OnUpdate()
    {
        UpdateCache();
        foreach (var module in modules.Where(module => module.moduleEnabled)) module.OnUpdate();
    }

    public static void OnRender()
    {
        foreach (var module in modules.Where(module => module.moduleEnabled)) module.OnRender();
    }

    public static void OnInput()
    {
        foreach (var module in modules.Where(module => module.keycode != KeyCode.None && Input.GetKeyUp(module.keycode))) module.Toggle();
    }

    // retarded ik
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        foreach (var module in modules.Where(module => module.moduleEnabled)) module.SetEnabled(true);
        foreach (var module in modules.Where(module => module.moduleEnabled)) module.OnSceneChange(scene, mode);
    }

}