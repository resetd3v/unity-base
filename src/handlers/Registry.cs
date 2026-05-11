#region

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx.Unity.Mono;
using plugin.events;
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
        Logger.Info($"registered: {modules.Count} modules | {commands.Count} cmds");
    }
    
    private static void Register()
    {
        modules.AddRange(GetType<Module>().Select(type => (Module)Activator.CreateInstance(type)));
        // commands.AddRange(GetType<Command>().Select(type => (Command)Activator.CreateInstance(type)));
        
        eventTargets.AddRange(modules.Where(module => module.enabled).Select(RegisterEvent));
        Events.onUpdate += UpdateCache;

    }

    // notes to remember after smoke break
    // reflection to find module files | maybe copy and use harmonypatch annotiation? make module info annotation
    public static Type[] GetType<T>()
    {
        Assembly thisAssembly = Assembly.GetExecutingAssembly();
        return thisAssembly.GetTypes().Where(type => type.BaseType == typeof(T)).ToArray();
    }

    public static T Get<T>() {
        return modules.OfType<T>().FirstOrDefault()
            ?? commands.OfType<T>().FirstOrDefault() 
            ?? eventTargets.OfType<T>().FirstOrDefault();
    }
    
    public static Module RegisterEvent(Module target)
    {
        if (eventTargets.Contains(target)) return target;
        
        typeof(Events)
                .GetEvents().ForEachParallel(eventTarget => {
                    var addMethod = eventTarget.GetAddMethod();
                    var delegateType = eventTarget.EventHandlerType;
                    
                    Logger.Debug($"registering event: {eventTarget.EventHandlerType.Name}");
                    var handler = Delegate.CreateDelegate(delegateType, target, eventTarget.EventHandlerType.Name);
                    addMethod.Invoke(null, [handler]);
                });
        
        eventTargets.Add(target);
        return target;
    }

    public static Module UnregisterEvent(Module target) {
        if (!eventTargets.Contains(target)) return target;

        typeof(Events)
            .GetEvents().ForEachParallel(eventTarget => {
                var delMethod = eventTarget.GetRemoveMethod();
                var delegateType = eventTarget.EventHandlerType;

                Logger.Debug($"de-registering event: {eventTarget.EventHandlerType.Name}");
                var handler = Delegate.CreateDelegate(delegateType, target, eventTarget.EventHandlerType.Name);
                delMethod.Invoke(null, [handler]);
            });

        eventTargets.Remove(target);
        return target;
    }

    private static void UpdateCache()
    {
        //if (!Cache.selfPlayer) Cache.selfPlayer = Settings.Instance.localPlayer?.gameObject;
        Cache.selfPlayer = GameObject.FindObjectsByType<PlayerController>(FindObjectsSortMode.None).FirstOrDefault(p => p.isLocalPlayer)?.gameObject;
        if (Cache.minesweepers == null && Cache.minesweepers?.Length == 0)
            Cache.minesweepers = GameObject.FindObjectsOfType<Minesweeper>();
    }

    public static void OnInput()
    {
        // foreach (var module in modules.Where(module => module.keycode != KeyCode.None && Input.GetKeyUp(module.keycode))) module.Toggle();
    }

    public static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        foreach (var module in modules.Where(module => module.enabled)) module.SetEnabled(true);
        Events.Post<Events.OnSceneChange>([scene, mode]);
    }
}