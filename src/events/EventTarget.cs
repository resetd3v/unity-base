using System;
using System.Linq;
using plugin.features.modules;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace plugin.events;

public class EventTarget
{
    public virtual void OnStart(){}
    public virtual void OnUpdate(){}
    public virtual void OnRender() {}
    public virtual void OnInput(){}
    public virtual void OnSceneChange(Scene scene, LoadSceneMode mode){}
}
