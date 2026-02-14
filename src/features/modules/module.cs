#region

using static plugin.handlers.Registry;
using UnityEngine;
using UnityEngine.SceneManagement;

#endregion

namespace plugin.features.modules;
// extending monobehaviour is prob bad and causing MASSIVE mem usage but is used for inject
// can probably move DontDestroyOnLoad to OnStart in plugin.cs by finding Inject module and Inject.atmoGO 
public class Module(
    string name,
    Category category,
    string description,
    KeyCode keycode = KeyCode.None,
    bool enabled = false)
    : MonoBehaviour {
    
    public string moduleName { get; } = name;
    public Category category { get; } = category;
    public string description { get; } = description;
    public KeyCode keycode { get; } = keycode;
    public bool moduleEnabled = enabled;

    public Module(string name, Category category, string description, bool enabled) : this(name, category, description, KeyCode.None, enabled) { }

    // runs on client start NOT onenable
    public virtual void OnStart() {}
    public virtual void OnEnable() { }
    public virtual void OnDisable() { }
    public virtual void OnUpdate() {}
    public virtual void OnExit() { }
    public virtual void OnRender() { }
    public virtual void OnSceneChange(Scene scene, LoadSceneMode mode) {}

    public void Toggle()
    {
        SetEnabled(!moduleEnabled);
    }

    public void SetEnabled(bool state)
    {
        moduleEnabled = state;
        if (moduleEnabled)
        {
            RegisterEvent(this);
            OnEnable();
        }
        else
        {
            OnDisable();
            UnregisterEvent(this);
        }
    }
    
}