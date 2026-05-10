#region

using plugin.events;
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
    : EventTarget {
    // : MonoBehaviour {
    
    public string name { get; } = name;
    public Category category { get; } = category;
    public string description { get; } = description;
    public KeyCode keycode { get; } = keycode;
    public bool enabled = enabled;
    public bool hidden = false;

    public Module(string name, Category category, string description, bool enabled) : this(name, category, description, KeyCode.None, enabled) { }
    
    public virtual void OnEnable() {}
    public virtual void OnDisable() {}

    public void Toggle()
    {
        SetEnabled(!enabled);
    }

    public void SetEnabled(bool state)
    {
        enabled = state;
        if (enabled)
        {
            // RegisterEvent(this);
            OnEnable();
        }
        else
        {
            OnDisable();
            // UnregisterEvent(this);
        }
    }
}